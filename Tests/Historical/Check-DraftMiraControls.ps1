# Compatibility entry point: the replacement grid/clone screen was removed.
param([string]$Root=(Join-Path $PSScriptRoot '..'))
& "$PSScriptRoot/Check-MiraRestore.ps1" -Root $Root
