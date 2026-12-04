# docx_a_pdf.ps1 — Convierte documentos Word a PDF (y .doc a .docx) con Microsoft Word por COM.
#
# Propósito: cada documento del repositorio se entrega en .docx y .pdf (regla del grupo, V2 §3.3).
# Antes de exportar actualiza los campos (índice, número de página) para que el PDF quede completo.
# Se usa Word porque LibreOffice no está instalado en el equipo del administrador; el resultado es
# equivalente a «Archivo → Guardar como → PDF».
#
# Uso:
#   powershell -File docs/herramientas/docx_a_pdf.ps1 ruta1.docx [ruta2.docx ...]
#   powershell -File docs/herramientas/docx_a_pdf.ps1 -ActualizarDocx generado.docx   (guarda también el .docx
#        con el índice actualizado; usar SOLO con documentos generados por docs/herramientas, nunca con
#        documentos escritos por los integrantes)
#   powershell -File docs/herramientas/docx_a_pdf.ps1 -ADocx plantillas/archivo.doc
# Proyecto: ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil
param(
    [switch]$ADocx,
    [switch]$ActualizarDocx,
    [Parameter(Mandatory = $true, ValueFromRemainingArguments = $true)][string[]]$Rutas
)

$ErrorActionPreference = 'Stop'
$formatoPdf = 17   # wdFormatPDF
$formatoDocx = 16  # wdFormatXMLDocument
$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
$fallos = 0
try {
    foreach ($ruta in $Rutas) {
        $origen = (Resolve-Path $ruta).Path
        $documento = $null
        try {
            $documento = $word.Documents.Open($origen, $false, $false)
            if ($ADocx) {
                $destino = [IO.Path]::ChangeExtension($origen, '.docx')
                $documento.SaveAs2($destino, $formatoDocx)
            }
            else {
                foreach ($indice in $documento.TablesOfContents) { $indice.Update() }
                $documento.Fields.Update() | Out-Null
                foreach ($seccion in $documento.Sections) {
                    foreach ($pie in $seccion.Footers) { $pie.Range.Fields.Update() | Out-Null }
                }
                if ($ActualizarDocx) { $documento.Save() }  # sin el modificador, el .docx original no se toca
                $destino = [IO.Path]::ChangeExtension($origen, '.pdf')
                $documento.SaveAs2($destino, $formatoPdf)
            }
            Write-Output "OK  $destino"
        }
        catch {
            # No se silencia: se informa el archivo y el motivo, y se continúa con los demás.
            $fallos++
            Write-Error "FALLO al convertir ${origen}: $($_.Exception.Message)" -ErrorAction Continue
        }
        finally {
            if ($documento) { $documento.Close($false) }
        }
    }
}
finally {
    $word.Quit()
    [void][System.Runtime.InteropServices.Marshal]::ReleaseComObject($word)
}
exit $fallos
