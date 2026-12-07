def recordStage(String key, Closure action) {
    String status = 'FAILURE'
    try {
        action()
        status = 'SUCCESS'
    } finally {
        writeFile file: "${env.RESULTS_DIR}/stages/${key}.txt", text: status, encoding: 'UTF-8'
    }
}

pipeline {
    agent any
    options {
        skipDefaultCheckout(true)
        disableConcurrentBuilds()
        timeout(time: 90, unit: 'MINUTES')
        timestamps()
        buildDiscarder(logRotator(numToKeepStr: '10'))
    }
    triggers { pollSCM('H/2 * * * *') }
    parameters {
        string(name: 'DOTNET_HOME', defaultValue: (params.DOTNET_HOME ?: 'C:/Program Files/dotnet'), description: 'Carpeta de .NET SDK 10.0.403')
        string(name: 'SCANNER_HOME', defaultValue: (params.SCANNER_HOME ?: 'C:/Tools/sonarscanner'), description: 'Carpeta de dotnet-sonarscanner 12.1.0')
        string(name: 'SONAR_URL', defaultValue: (params.SONAR_URL ?: 'http://localhost:9000'), description: 'Instancia SonarQube del laboratorio')
        string(name: 'PYTHON', defaultValue: (params.PYTHON ?: 'python'), description: 'Python 3')
        string(name: 'PWSH', defaultValue: (params.PWSH ?: 'pwsh'), description: 'Ejecutable de PowerShell 7')
        string(name: 'JMETER_HOME', defaultValue: (params.JMETER_HOME ?: 'C:/Tools/apache-jmeter-5.6.3'), description: 'Apache JMeter')
        string(name: 'ZAP_HOME', defaultValue: (params.ZAP_HOME ?: 'C:/Tools/ZAP_2.17.0'), description: 'OWASP ZAP')
        string(name: 'GH_EXE', defaultValue: (params.GH_EXE ?: 'gh'), description: 'GitHub CLI autenticada para los issues del equipo')
        string(name: 'CHROMEDRIVER_DIR', defaultValue: (params.CHROMEDRIVER_DIR ?: 'C:/Tools/chromedriver'), description: 'ChromeDriver compatible con Chrome')
    }
    tools { jdk 'JAVA21' }
    environment {
        DOTNET_ROOT = "${params.DOTNET_HOME}"
        DOTNET_CLI_HOME = "${WORKSPACE}/.dotnet-home"
        DOTNET_PROCESSOR_COUNT = '2'
        DOTNET_CLI_TELEMETRY_OPTOUT = '1'
        MSBUILDDISABLENODEREUSE = '1'
        SONAR_SCANNER_JAVA_OPTS = '-Xmx384m -XX:ActiveProcessorCount=2'
        SONAR_PROJECT = 'eshop-pr7-refactoring'
        SONAR_VERSION = 'jenkins-3'
        RESULTS_DIR = "ci-results/${BUILD_NUMBER}"
    }
    stages {
        stage('Checkout GitHub') {
            steps {
                script {
                    recordStage('checkout') {
                        // Keep Windows long-path support scoped to this checkout.
                        powershell 'git init; if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }; git config core.longpaths true; exit $LASTEXITCODE'
                        checkout scm
                    }
                }
            }
        }
        stage('Preparar herramientas') {
            steps {
                script {
                    recordStage('prepare') {
                        powershell './ci/pr07.ps1 -Stage Prepare'
                        powershell '& $env:PYTHON ci/final.py prepare; exit $LASTEXITCODE'
                    }
                }
            }
        }
        stage('Iniciar Sonar') {
            steps {
                script {
                    recordStage('sonar-begin') {
                        withCredentials([string(credentialsId: 'pr07-sonarqube-token', variable: 'SONAR_TOKEN')]) {
                            powershell './ci/pr07.ps1 -Stage Begin'
                        }
                    }
                }
            }
        }
        stage('Compilar proyecto') {
            steps {
                script {
                    recordStage('compile') {
                        powershell '& $env:PYTHON ci/final.py build; exit $LASTEXITCODE'
                    }
                }
            }
        }
        stage('Pruebas unitarias') {
            steps {
                script {
                    recordStage('unit') {
                        powershell './ci/pr07.ps1 -Stage Test'
                    }
                }
            }
        }
        stage('Persistencia SQLite e integracion HTTP') {
            steps {
                script {
                    recordStage('sqlite') {
                        powershell '& $env:PYTHON ci/final.py persistence; exit $LASTEXITCODE'
                    }
                }
            }
        }
        stage('Sonar y Quality Gate') {
            steps {
                script {
                    recordStage('gate') {
                        withCredentials([string(credentialsId: 'pr07-sonarqube-token', variable: 'SONAR_TOKEN')]) {
                            powershell './ci/pr07.ps1 -Stage Finish'
                        }
                    }
                }
            }
        }
        stage('Pruebas de API - Postman') {
            steps {
                script {
                    recordStage('newman') {
                        powershell '& $env:PYTHON ci/final.py api; exit $LASTEXITCODE'
                    }
                }
            }
        }
        stage('Pruebas funcionales - Selenium') {
            steps {
                script {
                    recordStage('selenium') {
                        powershell '& $env:PYTHON ci/final.py functional; exit $LASTEXITCODE'
                    }
                }
            }
        }
        stage('Rendimiento - JMeter') {
            steps {
                script {
                    recordStage('jmeter') {
                        powershell '& $env:PYTHON ci/final.py performance; exit $LASTEXITCODE'
                    }
                }
            }
        }
        stage('Empaquetar aplicacion') {
            steps {
                script {
                    recordStage('package') {
                        powershell '& $env:PYTHON ci/final.py package; exit $LASTEXITCODE'
                    }
                }
            }
        }
        stage('Desplegar Docker y verificar') {
            steps {
                script {
                    recordStage('deploy') {
                        powershell '& $env:PYTHON ci/final.py deploy; exit $LASTEXITCODE'
                    }
                }
            }
        }
        stage('Seguridad - ZAP pasivo') {
            steps {
                script {
                    recordStage('zap') {
                        powershell '& $env:PYTHON ci/final.py security; exit $LASTEXITCODE'
                    }
                }
            }
        }
    }
    post {
        always {
            script {
                if (fileExists("${env.RESULTS_DIR}/junit.xml")) {
                    junit testResults: "${env.RESULTS_DIR}/**/junit.xml", allowEmptyResults: false
                }
                if (fileExists('ci/report_build.py')) {
                    withEnv(["PIPELINE_RESULT=${currentBuild.currentResult}"]) {
                        catchError(buildResult: 'UNSTABLE', stageResult: 'FAILURE', message: 'Falló la publicación de resultados en GitHub') {
                            powershell '& $env:PYTHON ci/report_build.py --result $env:PIPELINE_RESULT --gh $env:GH_EXE; exit $LASTEXITCODE'
                        }
                    }
                }
                archiveArtifacts artifacts: "${env.RESULTS_DIR}/**", allowEmptyArchive: true, fingerprint: true
            }
        }
    }
}
