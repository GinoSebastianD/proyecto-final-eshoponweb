"""Etapas reproducibles del proyecto final. Solo objetivos locales de laboratorio."""
from pathlib import Path
import os,sys,subprocess as sp,time,json,urllib.request as u,socket,contextlib,xml.etree.ElementTree as ET,secrets,csv,statistics
ROOT=Path(__file__).resolve().parents[1]
os.chdir(ROOT)
RESULTS=(ROOT/os.environ.get('RESULTS_DIR','ci-results/local')).resolve(); RESULTS.mkdir(parents=True,exist_ok=True)
SCRATCH=ROOT/'.final'; SCRATCH.mkdir(exist_ok=True)
DOTNET=str(Path(os.environ['DOTNET_HOME'])/'dotnet.exe')
JAVA=str(Path(os.environ['JAVA_HOME'])/'bin/java.exe')
NODE=os.environ.get('NODE_EXE','C:/Program Files/nodejs/node.exe')
NPM=str(Path(NODE).parent/'npm.cmd')
ENV=dict(os.environ,DOTNET_ROOT=os.environ['DOTNET_HOME'],DOTNET_PROCESSOR_COUNT='2',Logging__LogLevel__Default='Warning')
OP=u.build_opener(u.ProxyHandler({}))
def run(args,**kw):
 print('Ejecutando: '+str(args[0])+' '+str(args[1] if len(args)>1 else ''),flush=True)
 if 'capture_output' not in kw:
  kw.setdefault('stdout',sys.stdout);kw.setdefault('stderr',sys.stderr)
 return sp.run([str(a) for a in args],check=True,env=kw.pop('env',ENV),creationflags=sp.CREATE_NO_WINDOW,**kw)
def get(url):
 with OP.open(url,timeout=10) as r:return r.read()
def wait(url,proc=None):
 for _ in range(90):
  if proc and proc.poll() is not None:raise RuntimeError('La aplicacion termino antes de estar disponible')
  try:return get(url)
  except OSError:time.sleep(1)
 raise RuntimeError('No responde '+url)
@contextlib.contextmanager
def app(name,port,**settings):
 with socket.socket() as s:
  if s.connect_ex(('127.0.0.1',port))==0:raise RuntimeError('Puerto ocupado: '+str(port))
 env=dict(ENV,ASPNETCORE_ENVIRONMENT='Development',UseOnlyInMemoryDatabase='true',SeedDemoUsers='true',**settings)
 with (RESULTS/(name+'-'+str(port)+'.log')).open('w',encoding='utf8') as log:
  p=sp.Popen([DOTNET,'bin/Debug/net10.0/'+name+'.dll','--urls',f'http://127.0.0.1:{port}'],cwd=ROOT/'src'/name,env=env,stdout=log,stderr=sp.STDOUT,creationflags=sp.CREATE_NO_WINDOW)
  try:
   wait(f'http://127.0.0.1:{port}'+('/api/catalog-brands' if name=='PublicApi' else '/'),p); yield
  finally:
   if p.poll() is None:p.terminate();p.wait(timeout=30)
def junit_from_xunit(source,dest):
 assemblies=ET.parse(source).getroot(); suites=ET.Element('testsuites')
 for assembly in assemblies.findall('assembly'):
  suite=ET.SubElement(suites,'testsuite',name='Selenium',tests=assembly.get('total','0'),failures=assembly.get('failed','0'),errors=assembly.get('errors','0'),time=assembly.get('time','0'))
  for test in assembly.findall('.//test'):
   case=ET.SubElement(suite,'testcase',name=test.get('method',test.get('name','')),classname=test.get('type','Selenium'),time=test.get('time','0'))
   if test.get('result')=='Fail':ET.SubElement(case,'failure').text=''.join(test.find('failure').itertext())
   if test.get('result')=='Skip':ET.SubElement(case,'skipped')
 ET.ElementTree(suites).write(dest,encoding='utf8',xml_declaration=True)
def prepare():
 for path in [DOTNET,JAVA,Path(os.environ['JMETER_HOME'])/'bin/ApacheJMeter.jar',Path(os.environ['ZAP_HOME'])/'zap-2.17.0.jar']:
  if not Path(path).exists():raise RuntimeError('Herramienta ausente: '+str(path))
 run([NPM,'ci','--prefix','api-tests','--no-audit','--no-fund'])
 (RESULTS/'commit.txt').write_text(sp.check_output(['git','rev-parse','HEAD'],text=True).strip())
def build():
 for project in ['tests/UnitTests/UnitTests.csproj','src/PublicApi/PublicApi.csproj','functional-tests/Lab06.Selenium/Lab06.Selenium.csproj','tests/FinalIntegrationTests/FinalIntegrationTests.csproj']:
  run([DOTNET,'build',project,'--no-incremental','-m:1','/p:UseSharedCompilation=false','/nodeReuse:false','--verbosity','minimal'])
def api():
 out=RESULTS/'api';out.mkdir(exist_ok=True)
 password=secrets.token_urlsafe(24)+'Aa1!'
 secret_file=SCRATCH/'newman-environment.json'
 secret_file.write_text(json.dumps({'values':[{'key':'demoPassword','value':password,'enabled':True}]}),encoding='utf8')
 try:
  with app('PublicApi',5198,DemoAccounts__InitialPassword=password):
   (out/'openapi.json').write_bytes(get('http://127.0.0.1:5198/swagger/v1/swagger.json'))
   run([NODE,'api-tests/node_modules/newman/bin/newman.js','run','api-tests/eshop.postman_collection.json','--environment',secret_file,
        '--reporters','cli,junit','--reporter-junit-export',out/'junit.xml'])
 finally:
  secret_file.unlink(missing_ok=True)
def persistence():
 out=RESULTS/'persistence';out.mkdir(exist_ok=True)
 try:run([DOTNET,'test','tests/FinalIntegrationTests/FinalIntegrationTests.csproj','--no-build','--logger','trx;LogFileName=persistence.trx','--results-directory',out,'--collect:XPlat Code Coverage','--','DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover'])
 finally:
  if (out/'persistence.trx').exists():
   source=ET.parse(out/'persistence.trx');ns={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
   results=source.findall('.//t:UnitTestResult',ns)
   cases={test.get('id'):test.find('t:TestMethod',ns).get('className') for test in source.findall('.//t:UnitTest',ns)}
   suite=ET.Element('testsuite',name='FinalIntegrationTests',tests=str(len(results)),failures=str(sum(t.get('outcome')=='Failed' for t in results)),errors='0')
   for test in results:
    case=ET.SubElement(suite,'testcase',name=test.get('testName'),classname=cases.get(test.get('testId'),'FinalIntegrationTests'))
    if test.get('outcome')=='Failed':ET.SubElement(case,'failure').text=''.join(test.itertext())
    elif test.get('outcome')!='Passed':ET.SubElement(case,'skipped')
   ET.ElementTree(suite).write(out/'junit.xml',encoding='utf8',xml_declaration=True)
def functional():
 out=RESULTS/'functional'
 try:run([os.environ.get('PWSH','pwsh'),'-NoProfile','-File','functional-tests/Lab06.Selenium/run-lab.ps1','-Dotnet',DOTNET,'-Results',out,'-SkipBuild'])
 finally:
  if (out/'xunit.xml').exists():junit_from_xunit(out/'xunit.xml',out/'junit.xml')
def performance():
 out=RESULTS/'performance'
 run([sys.executable,'performance-tests/Lab07.JMeter/run.py','--phase','carga100','--dotnet',DOTNET,'--jmeter',os.environ['JMETER_HOME'],'--java',JAVA,'--work',SCRATCH/('load-'+os.environ.get('BUILD_NUMBER','local')),'--output',out])
 rows=list(csv.DictReader((out/'carga100/aggregate.csv').open(encoding='utf8')))
 cases=[r for r in rows if r['label'].startswith('TC')]
 failures=sum(r['success'].lower()!='true' for r in cases)
 summary={'samples':len(cases),'failures':failures,'errorPercent':round(100*failures/max(len(cases),1),2),'meanMs':round(statistics.mean(float(r['elapsed']) for r in cases),2),'p95Ms':sorted(float(r['elapsed']) for r in cases)[int(.95*(len(cases)-1))]}
 (out/'summary.json').write_text(json.dumps(summary,indent=2))
 print(json.dumps(summary),flush=True)
 if failures:raise RuntimeError('JMeter detecto fallos: '+str(failures))
def security():
 out=RESULTS/'security';out.mkdir(exist_ok=True)
 home=SCRATCH/('zap-home-'+os.environ.get('BUILD_NUMBER','local'));home.mkdir(exist_ok=True)
 web='http://localhost:5297'
 api_base='http://localhost:5298'
 urls=[
  web+'/', web+'/Basket', web+'/Identity/Account/Login', web+'/Admin',
  api_base+'/swagger/index.html', api_base+'/swagger/v1/swagger.json',
  api_base+'/api/catalog-items?PageSize=10&PageIndex=0',
  api_base+'/api/catalog-brands', api_base+'/api/catalog-types',
 ]
 for url in urls:
  wait(url)
 requests='\n'.join(
  f'      - url: "{url}"\n        method: GET\n        responseCode: 200' for url in urls
 )
 plan=f'''env:
  contexts:
    - name: final-local
      urls: ["{web}/", "{api_base}/"]
      includePaths: ['http://localhost:5297/.*', 'http://localhost:5298/.*']
  parameters:
    failOnError: true
    progressToStdout: true
jobs:
  - type: passiveScan-config
    parameters:
      scanOnlyInScope: true
  - type: requestor
    requests:
{requests}
  - type: passiveScan-wait
    parameters:
      maxDuration: 2
  - type: report
    parameters:
      template: traditional-html
      reportDir: "{out.as_posix()}"
      reportFile: zap-report.html
      reportTitle: Proyecto final - análisis pasivo ZAP
  - type: report
    parameters:
      template: traditional-json
      reportDir: "{out.as_posix()}"
      reportFile: zap-report.json
'''
 (out/'plan.yaml').write_text(plan,encoding='utf8')
 args=[JAVA,'-Xmx768m','-XX:ActiveProcessorCount=2','-jar',Path(os.environ['ZAP_HOME'])/'zap-2.17.0.jar','-cmd','-host','127.0.0.1','-port','18296','-dir',home,'-config','autoupdate.checkOnStart=false','-config','connection.mode=safe','-autorun',out/'plan.yaml']
 with (out/'execution.log').open('w',encoding='utf8') as log:
  result=sp.run([str(x) for x in args],stdout=log,stderr=sp.STDOUT,env=ENV,creationflags=sp.CREATE_NO_WINDOW,timeout=600)
 if result.returncode not in [0,2]:raise RuntimeError('ZAP fallo; revisar execution.log')
 data=json.loads((out/'zap-report.json').read_text(encoding='utf-8-sig'))
 sites=[site for site in data.get('site',[]) if site.get('@name') in {web,api_base}]
 if {site['@name'] for site in sites}!={web,api_base}:
  raise RuntimeError('El informe ZAP no contiene ambos servicios locales esperados')
 alerts=[a for site in sites for a in site.get('alerts',[])]
 summary={'exitCode':result.returncode,'scope':'Análisis pasivo sin autenticación de solicitudes GET','target':web+'/','urls':urls,'alerts':[{'name':a['name'],'risk':a['riskdesc'],'riskCode':int(a['riskcode']),'count':a.get('count')} for a in alerts]}
 (out/'summary.json').write_text(json.dumps(summary,indent=2,ensure_ascii=False),encoding='utf8')
 print(json.dumps(summary,ensure_ascii=True),flush=True)
 if any(int(a.get('riskcode',0))>=2 for a in alerts):raise RuntimeError('ZAP detectó alertas de riesgo medio o alto')
def package():
 for name in ['PublicApi','Web']:
  run([DOTNET,'publish',f'src/{name}/{name}.csproj','-c','Release','-r','linux-x64','--self-contained','false','-p:UseAppHost=false','-m:1','/p:UseSharedCompilation=false','-o',SCRATCH/'publish'/name])
 # Blazor obtains API addresses from its static configuration, not container environment.
 file=SCRATCH/'publish/Web/wwwroot/appsettings.json'
 if file.exists():
  data=json.loads(file.read_text(encoding='utf-8-sig'));data['baseUrls']={'apiBase':'http://localhost:5298/api/','webBase':'http://localhost:5297/'};file.write_text(json.dumps(data),encoding='utf8')
def docker(*args):
 return run(['wsl','-d','Ubuntu','-u','root','--','docker',*args],capture_output=True,text=True).stdout
def compose(*args):
 path=ROOT.as_posix();linux='/mnt/'+path[0].lower()+path[2:]
 return docker('compose','--env-file',linux+'/.env.final','-f',linux+'/infra/final/compose.yaml',*args)
def deploy():
 envfile=ROOT/'.env.final'
 if not envfile.exists():envfile.write_text('ESHOP_JWT_KEY='+secrets.token_hex(32)+'\n',encoding='utf8')
 lines=[line for line in envfile.read_text(encoding='utf-8-sig').splitlines() if not line.startswith('ESHOP_VERSION=')]
 if not any(line.startswith('ESHOP_DEMO_PASSWORD=') for line in lines):
  lines.append('ESHOP_DEMO_PASSWORD='+secrets.token_urlsafe(24)+'Aa1!')
 lines.append('ESHOP_VERSION='+sp.check_output(['git','rev-parse','--short','HEAD'],text=True).strip())
 envfile.write_text('\n'.join(lines)+'\n',encoding='utf8')
 print(compose('build'),flush=True)
 print(compose('up','-d','api'),flush=True)
 wait('http://localhost:5298/api/catalog-brands')
 print(compose('up','-d','web'),flush=True)
 body=wait('http://localhost:5297/')
 if b'eShopOnWeb' not in body:raise RuntimeError('La tienda no responde con el contenido esperado')
 data=json.loads(get('http://localhost:5298/api/catalog-items?PageSize=100&PageIndex=0'))
 count=len(data['catalogItems'])
 print(compose('restart','api'),flush=True)
 again=json.loads(wait('http://localhost:5298/api/catalog-items?PageSize=100&PageIndex=0'))
 if count!=len(again['catalogItems']):raise RuntimeError('El catalogo cambio tras reiniciar')
 out=RESULTS/'deployment';out.mkdir(exist_ok=True)
 (out/'containers.json').write_text(compose('ps','--format','json'),encoding='utf8')
 (out/'verification.json').write_text(json.dumps({'webStatus':200,'apiStatus':200,'productsBeforeRestart':count,'productsAfterRestart':len(again['catalogItems']),'database':'SQLite compartida, volumen Docker eshop-final_eshop-data','web':'http://localhost:5297','api':'http://localhost:5298','scope':'Demostracion local, cuentas demo, puertos limitados a loopback'},indent=2),encoding='utf8')
if __name__=='__main__':
 stages={'prepare':prepare,'build':build,'api':api,'persistence':persistence,'functional':functional,'performance':performance,'security':security,'package':package,'deploy':deploy}
 stages[sys.argv[1]]()

