# Code Auditing Tools (Evidence Guide)

Use this as your evidence for the rubric item **“Code Auditing Tools Implementation”**.

## 1) .NET Analyzers (Static Analysis)
This project enables built-in analyzers in `ChurchMS1.csproj`:
- `EnableNETAnalyzers=true`
- `AnalysisLevel=latest`
- `AnalysisMode=Recommended`

**Evidence to submit:**
- Screenshot of Visual Studio "Error List" showing analyzer warnings (or showing none).

## 2) Dependency Vulnerability Check
Run in the project folder:
```bash
cd ChurchMS1

dotnet restore

dotnet list package --vulnerable
```

**Evidence to submit:**
- Screenshot of the terminal output.

## 3) Optional IDE Plugin (SonarLint)
Install SonarLint in Visual Studio and run analysis.

**Evidence to submit:**
- Screenshot showing SonarLint issues list (or clean result).
