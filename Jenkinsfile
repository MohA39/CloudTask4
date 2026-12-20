pipeline {
    agent any

    stages {
        stage('Clone') {
            steps {
                checkout scm
            }
        }

        stage('Build') {
            steps {
                bat 'dotnet build Calculator.sln'
            }
        }

        stage('Test') {
            steps {
                bat 'dotnet test Calculator.sln --no-build --logger "junit;LogFilePath=TestResults/results.xml"'
            }
        }
    }

    post {
        always {
            junit allowEmptyResults: true, testResults: '**/TestResults/*.xml'
        }
    }
}
