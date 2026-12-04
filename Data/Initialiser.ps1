$ErrorActionPreference = 'Stop'
$chemin = $PSScriptRoot.Replace("'", "''")
$texte = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'GestionStock.sql') -Raw -Encoding UTF8
$texte = $texte.Replace('__DOSSIER_DATA__', $chemin)

$connexion = New-Object System.Data.SqlClient.SqlConnection
$connexion.ConnectionString = 'Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;Connect Timeout=30'
try {
    $connexion.Open()
    foreach ($lot in ($texte -split '(?im)^\s*GO\s*$')) {
        if ([string]::IsNullOrWhiteSpace($lot)) { continue }
        $commande = $connexion.CreateCommand()
        try {
            $commande.CommandText = $lot
            $null = $commande.ExecuteNonQuery()
        }
        finally {
            $commande.Dispose()
        }
    }
    Write-Output 'Base GestionStock initialisee. Donnees de demonstration chargees.'
}
finally {
    $connexion.Dispose()
}
