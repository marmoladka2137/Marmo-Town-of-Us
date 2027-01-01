# PowerShell 7. Read PE metadata without executing either plugin.
param([Parameter(Mandatory)][string]$PC, [Parameter(Mandatory)][string]$Android)
$ErrorActionPreference = 'Stop'
function Read-PluginIdentity([string]$Directory, [string]$Name) {
    $file = (Resolve-Path -LiteralPath (Join-Path $Directory $Name)).Path
    $stream = [IO.File]::OpenRead($file)
    try {
        $pe = [System.Reflection.PortableExecutable.PEReader]::new($stream)
        $md = [System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
        $module = $md.GetModuleDefinition()
        if ($md.GetString($module.Name) -ne $Name) { throw "Unexpected module in $file" }
        $resources = foreach ($handle in $md.ManifestResources) {
            $md.GetString($md.GetManifestResource($handle).Name)
        }
        [pscustomobject]@{
            Name = $Name
            MVID = $md.GetGuid($module.Mvid)
            SHA256 = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
            Resources = $resources
        }
    } finally {
        if ($pe) { $pe.Dispose() }
        $stream.Dispose()
    }
}
foreach ($name in 'TOU-Marmo.dll','MiraAPI.dll') {
    $a = Read-PluginIdentity $PC $name
    $b = Read-PluginIdentity $Android $name
    if ($a.MVID -ne $b.MVID -or $a.SHA256 -ne $b.SHA256) {
        throw "$name differs between platforms. Copy the same build to both."
    }
    if ($name -eq 'TOU-Marmo.dll') {
        foreach ($bundle in 'tou-assets','legacy-assets') {
            foreach ($target in 'win','android') {
                $key = "TownOfUs.Resources.$bundle-$target.bundle"
                if ($a.Resources -cnotcontains $key) { throw "Missing $key. Use the All build." }
            }
        }
    }
    $a | Select-Object Name,MVID,SHA256
}
