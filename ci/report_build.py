"""Publish a static report in Jenkins and update the team project's tracking issue."""

import argparse
import html
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import xml.etree.ElementTree as ET


REPOSITORY = 'GinoSebastianD/proyecto-final-eshoponweb'
TRACKING_ISSUE = 5
STAGES = {
    'checkout': 'Checkout', 'prepare': 'Preparación', 'sonar-begin': 'Inicio de SonarQube',
    'compile': 'Compilación', 'unit': 'Pruebas unitarias', 'sqlite': 'SQLite e integración HTTP', 'gate': 'Quality Gate',
    'newman': 'Postman / Newman', 'selenium': 'Selenium', 'jmeter': 'JMeter', 'package': 'Empaquetado',
    'deploy': 'Docker Compose', 'zap': 'OWASP ZAP pasivo',
}
REPORTS = {
    'unit-tests.trx': 'xUnit · TRX', 'junit.xml': 'xUnit · JUnit',
    'persistence/persistence.trx': 'Integración · TRX', 'persistence/junit.xml': 'Integración · JUnit', 'api/junit.xml': 'Postman / Newman · JUnit',
    'api/openapi.json': 'Contrato OpenAPI', 'functional/xunit.html': 'Selenium · HTML',
    'functional/junit.xml': 'Selenium · JUnit', 'performance/summary.html': 'JMeter · métricas HTML',
    'performance/carga100/dashboard/index.html': 'JMeter · Dashboard HTML', 'security/zap-report.html': 'OWASP ZAP · HTML',
    'sonar-report.html': 'SonarQube · HTML', 'deployment/verification.json': 'Despliegue y persistencia',
}


def json_artifact(root, name):
    path = root / name
    if not path.is_file():
        return {}
    try:
        return json.loads(path.read_text(encoding='utf-8-sig'))
    except (OSError, ValueError):
        print(f'Artefacto incompleto: {name}', file=sys.stderr)
        return {}


def junit(root, name):
    path = root / name
    if not path.is_file():
        return None
    try:
        cases = ET.parse(path).findall('.//testcase')
    except (OSError, ET.ParseError):
        print(f'Artefacto incompleto: {name}', file=sys.stderr)
        return None
    return f'{sum(case.find("failure") is None and case.find("error") is None and case.find("skipped") is None for case in cases)}/{len(cases)} aprobadas'


def summarize(root):
    sonar = json_artifact(root, 'sonar-report.json')
    measures = {metric['metric']: metric['value'] for metric in sonar.get('measures', [])}
    load = json_artifact(root, 'performance/summary.json')
    zap = json_artifact(root, 'security/summary.json')
    deployment = json_artifact(root, 'deployment/verification.json')
    return {
        'unit': junit(root, 'junit.xml'), 'sqlite': junit(root, 'persistence/junit.xml'),
        'newman': junit(root, 'api/junit.xml'), 'selenium': junit(root, 'functional/junit.xml'),
        'gate': f"{sonar.get('qualityGate')}, cobertura {measures.get('coverage')} %, duplicación {measures.get('duplicated_lines_density')} %" if sonar else None,
        'jmeter': f"{load['samples']} muestras, {load['failures']} fallos, p95 {load['p95Ms']} ms" if load else None,
        'zap': f"{len(zap['urls'])} rutas, {sum(a['riskCode'] >= 2 for a in zap['alerts'])} alertas medias o altas" if zap else None,
        'deploy': f"Web HTTP {deployment['webStatus']}, API HTTP {deployment['apiStatus']}, {deployment['productsAfterRestart']} productos persistidos" if deployment else None,
    }


def publish(root, result):
    metrics = summarize(root)
    stage_dir = root / 'stages'
    rows = []
    for key, title in STAGES.items():
        path = stage_dir / f'{key}.txt'
        status = path.read_text(encoding='utf-8').strip() if path.is_file() else 'NO EJECUTADA'
        rows.append((title, status, metrics.get(key) or ''))
    commit_file = root / 'commit.txt'
    commit = commit_file.read_text(encoding='utf-8-sig').strip() if commit_file.is_file() else os.environ.get('GIT_COMMIT', '')
    if not re.fullmatch(r'[a-f0-9]{40}', commit):
        commit = 'Sin revisión disponible'
    build = os.environ['BUILD_NUMBER']
    report = {'build': build, 'commit': commit, 'result': result, 'stages': rows}
    (root / 'pipeline-summary.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')

    load = json_artifact(root, 'performance/summary.json')
    if load:
        labels = {'samples': 'Muestras TC', 'failures': 'Fallos', 'errorPercent': 'Errores (%)',
                  'meanMs': 'Media (ms)', 'p95Ms': 'Percentil 95 (ms)'}
        metrics = ''.join(f'<tr><th scope="row">{label}</th><td>{html.escape(str(load[key]))}</td></tr>'
                          for key, label in labels.items())
        (root / 'performance/summary.html').write_text(
            f'<!doctype html><html lang="es"><meta charset="utf-8"><title>JMeter en Jenkins</title>'
            f'<h1>JMeter en Jenkins #{html.escape(build)}</h1><p>Revisión <code>{html.escape(commit)}</code>.</p>'
            f'<table>{metrics}</table><p><a href="carga100/dashboard/index.html">Dashboard de JMeter</a></p></html>',
            encoding='utf-8')

    cells = ''.join('<tr>' + ''.join(f'<td>{html.escape(value)}</td>' for value in row) + '</tr>' for row in rows)
    links = ''.join(f'<li><a href="{link}">{html.escape(label)}</a></li>'
                    for link, label in REPORTS.items() if (root / link).is_file())
    page = f'''<!doctype html><html lang="es"><meta charset="utf-8"><title>Resultados del pipeline</title>
<h1>Resultados de Jenkins #{html.escape(build)}</h1><p>Estado {html.escape(result)}. Revisión <code>{html.escape(commit)}</code>.</p>
<table><thead><tr><th scope="col">Etapa</th><th scope="col">Estado</th><th scope="col">Medición</th></tr></thead>
<tbody>{cells}</tbody></table><h2>Informes del build</h2><ul>{links}</ul></html>'''
    (root / 'index.html').write_text(page, encoding='utf-8')
    return report


def notify(root, report, gh):
    def api(endpoint, *args, body=None):
        command = [gh, 'api', endpoint, *args]
        if body is not None:
            command += ['--input', '-']
        completed = subprocess.run(command, input=json.dumps(body) if body is not None else None,
                                   encoding='utf-8', capture_output=True, check=False)
        if completed.returncode:
            raise RuntimeError(f'GitHub API no completó {endpoint} (código {completed.returncode})')
        return json.loads(completed.stdout) if completed.stdout.strip() else None

    build = report['build']
    if not build.isdigit():
        raise ValueError('Número de build inválido')
    marker = f'<!-- eshop-jenkins-grupal-build:{build} -->'
    header = [marker, f"## Jenkins #{build} · {report['result']}", '', f"Commit `{report['commit']}`.", '',
              '| Etapa | Resultado | Medición |', '| --- | --- | --- |']
    rows = ['| ' + ' | '.join(value.replace('|', '\\|').replace('\n', ' ') for value in row) + ' |' for row in report['stages']]
    body = '\n'.join(header + rows)
    prefix = f'repos/{REPOSITORY}/issues'
    pages = api(f'{prefix}/{TRACKING_ISSUE}/comments?per_page=100', '--paginate', '--slurp')
    existing = next((comment for page in pages for comment in page if marker in comment['body']), None)
    if existing is None:
        comment = api(f'{prefix}/{TRACKING_ISSUE}/comments', '--method', 'POST', body={'body': body})
    else:
        comment = api(f'{prefix}/comments/{existing["id"]}', '--method', 'PATCH', body={'body': body})

    issue_url = None
    if report['result'] == 'FAILURE':
        title = f'Jenkins #{build} falló en CI/CD'
        pages = api(f'{prefix}?state=all&labels=correccion&per_page=100', '--paginate', '--slurp')
        issue = next((item for page in pages for item in page if item['title'] == title and 'pull_request' not in item), None)
        if issue is None:
            issue = api(prefix, '--method', 'POST', body={'title': title, 'body': body + f'\n\nSeguimiento en #{TRACKING_ISSUE}.',
                                                          'labels': ['correccion']})
        issue_url = issue['html_url']
    feedback = {'comment': comment['html_url'], 'incident': issue_url, 'build': build}
    (root / 'github-notification.json').write_text(json.dumps(feedback, indent=2), encoding='utf-8')
    print(f"Seguimiento actualizado en GitHub: {feedback['comment']}")


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--result', required=True, choices=['SUCCESS', 'UNSTABLE', 'ABORTED', 'FAILURE', 'NOT_BUILT'])
    parser.add_argument('--gh')
    args = parser.parse_args()
    root = Path(os.environ['RESULTS_DIR'])
    root.mkdir(parents=True, exist_ok=True)
    summary = publish(root, args.result)
    if args.gh:
        notify(root, summary, args.gh)
