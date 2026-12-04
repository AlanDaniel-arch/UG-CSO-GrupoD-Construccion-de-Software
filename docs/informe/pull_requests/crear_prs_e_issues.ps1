# crear_prs_e_issues.ps1 — Abre los 8 Pull Requests encadenados del cierre de la U1 y los 10 issues de verificación.
#
# Por qué existe: en la sesión que preparó el cierre no había GitHub CLI y el conector de GitHub no
# tenía permiso de escritura (403), así que las ramas se subieron pero los PR e issues no se pudieron
# abrir. Este script lo hace con la cuenta del administrador.
# Requisitos: GitHub CLI (winget install GitHub.cli) y `gh auth login` con @AlanDaniel-arch.
# Uso (desde la raíz del repositorio): powershell -ExecutionPolicy Bypass -File docs/informe/pull_requests/crear_prs_e_issues.ps1
# Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
$ErrorActionPreference = 'Stop'
$repo = 'AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software'
$dir = 'docs/informe/pull_requests'

gh auth status | Out-Null   # falla con un mensaje claro si no hay sesión

# PR encadenados: cada uno usa como base la rama de la fase anterior (se unen en este orden).
$prs = @(
    @{ head = 'alan/inventario-inicial';               base = 'main';                                   titulo = 'docs: inventario del estado inicial (Fase 0)';                         cuerpo = '00_inventario-inicial.md' },
    @{ head = 'alan/compilacion-csharp';               base = 'alan/inventario-inicial';                titulo = 'fix: C# compila y se ejecuta; script SQL repetible y solución (Fase 1)'; cuerpo = '01_compilacion-csharp.md' },
    @{ head = 'alan/u1-s6-tolerancia-fallos-integrada'; base = 'alan/compilacion-csharp';                titulo = 'feat: tolerancia a fallos integrada con la rama de Jefferson (Fase 2)';    cuerpo = '02_tolerancia-fallos.md' },
    @{ head = 'alan/u1-s5-plan-de-pruebas';            base = 'alan/u1-s6-tolerancia-fallos-integrada'; titulo = 'test: pruebas xUnit y plan de pruebas S5/S6 (Fase 3)';                   cuerpo = '03_plan-de-pruebas.md' },
    @{ head = 'alan/implementacion-modulos';           base = 'alan/u1-s5-plan-de-pruebas';             titulo = 'feat: módulos M2, M3 y M4 y capa de servicios (Fase 4)';                 cuerpo = '04_implementacion-modulos.md' },
    @{ head = 'alan/u1-s6-documentos';                 base = 'alan/implementacion-modulos';            titulo = 'docs: diseño actualizado v3.0, artículo, bitácoras y READMEs (Fase 5)';   cuerpo = '05_documentos.md' },
    @{ head = 'alan/ci-y-plantillas';                  base = 'alan/u1-s6-documentos';                  titulo = 'ci: integración continua, plantillas y verificación final (Fases 6-7)';  cuerpo = '06_ci-y-plantillas.md' },
    @{ head = 'alan/informe-final';                    base = 'alan/ci-y-plantillas';                   titulo = 'docs: informe final y plan de verificación del equipo (Fases 8-9)';       cuerpo = '07_informe-final.md' }
)
$pie = "`n`n🤖 Generated with [Claude Code](https://claude.com/claude-code)"
foreach ($pr in $prs) {
    $existente = gh pr list --repo $repo --head $pr.head --state all --json number --jq '.[0].number'
    if ($existente) { Write-Output "Ya existe el PR #$existente para $($pr.head)"; continue }
    $tmp = New-TemporaryFile
    (Get-Content "$dir/$($pr.cuerpo)" -Raw -Encoding utf8) + $pie | Set-Content $tmp -Encoding utf8
    gh pr create --repo $repo --head $pr.head --base $pr.base --title $pr.titulo --body-file $tmp
    Remove-Item $tmp
}

# Issues de verificación (uno por integrante). Si un usuario no es colaborador, GitHub rechaza la
# asignación: se crea el issue sin asignar (el cuerpo ya lo menciona con @usuario).
gh label create verificacion --repo $repo --color 0E8A16 --description 'Verificación humana antes de una entrega' --force | Out-Null
foreach ($linea in Get-Content 'docs/informe/issues/indice.txt' -Encoding utf8) {
    if (-not $linea.Trim()) { continue }
    $n, $usuario, $titulo, $archivo = $linea.Split('|')
    gh issue create --repo $repo --title $titulo --label verificacion --assignee $usuario --body-file $archivo
    if ($LASTEXITCODE -ne 0) {
        Write-Output "No se pudo asignar a @$usuario (¿no es colaborador?): se crea sin asignar."
        gh issue create --repo $repo --title $titulo --label verificacion --body-file $archivo
    }
}
Write-Output 'Listo. Anota los números de los issues en docs/informe/VERIFICACION_DEL_EQUIPO.md (tabla resumen).'
