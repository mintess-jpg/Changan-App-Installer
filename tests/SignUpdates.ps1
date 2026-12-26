param([string]$Folder,[switch]$Initialize)
$ErrorActionPreference='Stop'
$c=New-Object System.Security.Cryptography.CspParameters(24)
$c.KeyContainerName='735.Connect.Release.1'
$c.Flags=[System.Security.Cryptography.CspProviderFlags]::UseNonExportableKey
if(!$Initialize){$c.Flags=[System.Security.Cryptography.CspProviderFlags]::UseExistingKey}
$r=New-Object System.Security.Cryptography.RSACryptoServiceProvider(3072,$c)
try{
 $public=[Convert]::ToBase64String($r.ExportParameters($false).Modulus)
 if($Initialize){return $public}
 if(!(Get-Content "$PSScriptRoot\..\src\Updates.cs" -Raw).Contains($public)){throw 'Unexpected release key'}
 $zip=@(Get-ChildItem -LiteralPath $Folder -Filter 'Changan-App-Installer-v*.zip')
 if($zip.Count -ne 1){throw 'Expected one versioned ZIP'}
 $tag=$zip[0].BaseName.Substring('Changan-App-Installer-'.Length)
 $lines=@($tag)
 $files=@(Get-ChildItem -LiteralPath $Folder -File | Where-Object Extension -in '.zip','.gz','.deb')
 if($files.Count -ne 3){throw 'Expected three packages'}
 foreach($f in $files){$lines+=(Get-FileHash $f.FullName).Hash.ToLowerInvariant()+' '+$f.Length+' '+$f.Name}
 $data=[Text.Encoding]::ASCII.GetBytes(($lines -join [char]10))
 [IO.File]::WriteAllBytes((Join-Path $Folder 'updates.txt'),$data)
 [IO.File]::WriteAllBytes((Join-Path $Folder 'updates.sig'),$r.SignData($data,'SHA256'))
}finally{$r.Dispose()}
