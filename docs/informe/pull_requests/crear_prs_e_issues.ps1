# crear_prs_e_issues.ps1 — Abre los 8 Pull Requests encadenados del cierre de la U1, los 10 issues de
# verificación (uno por integrante) y los 12 issues de control de cambios (CC-01 a CC-12).
#
# Por qué existe: en la sesión del 03/12/2026 no había GitHub CLI y el conector de GitHub no tenía permiso
# de escritura, así que las ramas se subieron pero los PR e issues no se abrieron. Este script lo hace con
# la cuenta del administrador. Es idempotente: si un PR (por rama) o un issue (por título) ya existe, no
# lo vuelve a crear.
# Requisitos: GitHub CLI (winget install GitHub.cli) y `gh auth login` con @AlanDaniel-arch.
# Uso (desde la raíz del repositorio): powershell -ExecutionPolicy Bypass -File docs/informe/pull_requests/crear_prs_e_issues.ps1
# Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
$ErrorActionPreference = 'Stop'
$repo = 'AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software'
$dir = 'docs/informe/pull_requests'
$utf8SinBom = New-Object System.Text.UTF8Encoding($false)
[Console]::OutputEncoding = $utf8SinBom   # gh escribe UTF-8; sin esto los títulos con tildes no coinciden

# gh puede estar instalado sin estar en el PATH de la consola actual.
if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
    $env:Path += ';' + (Join-Path $env:ProgramFiles 'GitHub CLI')
}

<#
.SYNOPSIS Ejecuta gh y detiene el script si termina con error (PowerShell no lo hace con programas externos).
#>
function Invoke-Gh {
    & gh @args
    if ($LASTEXITCODE -ne 0) { throw "gh $($args -join ' ') terminó con el código $LASTEXITCODE" }
}

<#
.SYNOPSIS Escribe un texto en un archivo temporal UTF-8 sin BOM (gh copiaría el BOM al cuerpo) y devuelve su ruta.
#>
function New-CuerpoTemporal([string] $texto) {
    $tmp = [System.IO.Path]::GetTempFileName()
    [System.IO.File]::WriteAllText($tmp, $texto, $utf8SinBom)
    return $tmp
}

Invoke-Gh auth status | Out-Null   # falla con un mensaje claro si no hay sesión

# --- 1. PR encadenados: cada uno usa como base la rama de la fase anterior (se unen en este orden).
$prs = @(
    @{ head = 'alan/inventario-inicial';                base = 'main';                                   revisores = 'JxstinAlvarado';                            titulo = 'docs: inventario del estado inicial (Fase 0)';                          cuerpo = '00_inventario-inicial.md' },
    @{ head = 'alan/compilacion-csharp';                base = 'alan/inventario-inicial';                revisores = 'aa1218-a,jeydevs';                          titulo = 'fix: C# compila y se ejecuta; script SQL repetible y solución (Fase 1)'; cuerpo = '01_compilacion-csharp.md' },
    @{ head = 'alan/u1-s6-tolerancia-fallos-integrada'; base = 'alan/compilacion-csharp';                revisores = 'jeydevs,andreathv2';                        titulo = 'feat: tolerancia a fallos integrada con la rama de Jefferson (Fase 2)';    cuerpo = '02_tolerancia-fallos.md' },
    @{ head = 'alan/u1-s5-plan-de-pruebas';             base = 'alan/u1-s6-tolerancia-fallos-integrada'; revisores = 'luisalberto95xx,MarckT17';                  titulo = 'test: pruebas xUnit y plan de pruebas S5/S6 (Fase 3)';                   cuerpo = '03_plan-de-pruebas.md' },
    @{ head = 'alan/implementacion-modulos';            base = 'alan/u1-s5-plan-de-pruebas';             revisores = 'aa1218-a,jeydevs';                          titulo = 'feat: módulos M2, M3 y M4 y capa de servicios (Fase 4)';                 cuerpo = '04_implementacion-modulos.md' },
    @{ head = 'alan/u1-s6-documentos';                  base = 'alan/implementacion-modulos';            revisores = 'JxstinAlvarado,elizabethbelindat-del,requelemejair15-svg'; titulo = 'docs: diseño actualizado v3.0, artículo, bitácoras y READMEs (Fase 5)'; cuerpo = '05_documentos.md' },
    @{ head = 'alan/ci-y-plantillas';                   base = 'alan/u1-s6-documentos';                  revisores = 'luisalberto95xx';                           titulo = 'ci: integración continua, plantillas y verificación final (Fases 6-7)';  cuerpo = '06_ci-y-plantillas.md' },
    @{ head = 'alan/informe-final';                     base = 'alan/ci-y-plantillas';                   revisores = 'requelemejair15-svg,elizabethbelindat-del'; titulo = 'docs: informe final y plan de verificación del equipo (Fases 8-9)';       cuerpo = '07_informe-final.md' }
)
$nota = "`n`n---`n> **Revisión.** El grupo aprobó el 05/12/2026 unir estos PR sin revisión previa por la fecha de cierre (15/12/2026). La verificación posterior queda en los issues con la etiqueta ``verificacion`` de cada integrante; las observaciones se corrigen en PR nuevos."
$pie = "`n`n🤖 Generated with [Claude Code](https://claude.com/claude-code)"
foreach ($pr in $prs) {
    $existente = Invoke-Gh pr list --repo $repo --head $pr.head --state all --json number --jq '.[0].number'
    if ($existente) { Write-Output "Ya existe el PR #$existente para $($pr.head)"; continue }
    $tmp = New-CuerpoTemporal ((Get-Content "$dir/$($pr.cuerpo)" -Raw -Encoding utf8) + $nota + $pie)
    $url = Invoke-Gh pr create --repo $repo --head $pr.head --base $pr.base --title $pr.titulo --body-file $tmp
    Remove-Item $tmp
    Write-Output "Creado: $url"
    # Los revisores van aparte: si GitHub rechaza a alguno, el PR ya existe y el cuerpo los menciona.
    & gh pr edit $url --repo $repo --add-reviewer $pr.revisores | Out-Null
    if ($LASTEXITCODE -ne 0) { Write-Output "  No se pudieron pedir revisiones a $($pr.revisores)" }
}

# --- 2. Etiquetas e inventario de issues existentes (para no duplicar).
Invoke-Gh label create verificacion --repo $repo --color 0E8A16 --description 'Verificación humana antes de una entrega' --force | Out-Null
Invoke-Gh label create control-de-cambios --repo $repo --color 5319E7 --description 'Solicitud de cambio del documento maestro (Tabla 28)' --force | Out-Null
$titulos = @(Invoke-Gh issue list --repo $repo --state all --limit 500 --json title --jq '.[].title')

# --- 3. Issues de verificación (uno por integrante; todos son colaboradores, así que se asignan).
foreach ($linea in Get-Content 'docs/informe/issues/indice.txt' -Encoding utf8) {
    if (-not $linea.Trim()) { continue }
    $n, $usuario, $titulo, $archivo = $linea.Split('|')
    if ($titulos -contains $titulo) { Write-Output "Ya existe: $titulo"; continue }
    $tmp = New-CuerpoTemporal (Get-Content $archivo -Raw -Encoding utf8)
    & gh issue create --repo $repo --title $titulo --label verificacion --assignee $usuario --body-file $tmp
    if ($LASTEXITCODE -ne 0) {
        Write-Output "No se pudo asignar a @${usuario}: se crea sin asignar (el cuerpo lo menciona)."
        Invoke-Gh issue create --repo $repo --title $titulo --label verificacion --body-file $tmp
    }
    Remove-Item $tmp
}

# --- 4. Issues de control de cambios CC-01 a CC-12 (paso 1 del procedimiento de la Tabla 28 del V2).
foreach ($linea in Get-Content 'docs/informe/issues/control_cambios.txt' -Encoding utf8) {
    if (-not $linea.Trim()) { continue }
    $id, $cambio, $seccion, $motivo, $evidencia = $linea.Split('|')
    $titulo = "[$id] $cambio"
    if ($titulos -contains $titulo) { Write-Output "Ya existe: $titulo"; continue }
    $cuerpo = @"
Solicitud de cambio del documento maestro (procedimiento de la Tabla 28 del V2). Registrada en la tabla «Control de cambios» del [diseño detallado ACTUALIZADO](https://github.com/AlanDaniel-arch/UG-CSO-GrupoD-Construccion-de-Software/blob/main/unidad-1/semana-06_T1_entrega-parcial/Diseno_Detallado_GrupoD_Actualizado.pdf).

| Campo | Valor |
|---|---|
| Identificador | **$id** |
| Cambio | $cambio |
| Sección del documento maestro | $seccion |
| Motivo | $motivo |
| Evidencia | ``$evidencia`` |

### Pasos
- [x] 1. Solicitud registrada (este issue).
- [x] 2. Cambio aplicado en el repositorio con su evidencia.
- [ ] 3. Aprobación en reunión, registrada en el acta de la bitácora — responsable: @requelemejair15-svg.
- [ ] 4. Cierre del issue enlazando el PR que lo aplica.
"@
    $tmp = New-CuerpoTemporal $cuerpo
    Invoke-Gh issue create --repo $repo --title $titulo --label control-de-cambios --body-file $tmp
    Remove-Item $tmp
}
Write-Output 'Listo. Anota los números de los issues en docs/informe/VERIFICACION_DEL_EQUIPO.md (tabla resumen).'
