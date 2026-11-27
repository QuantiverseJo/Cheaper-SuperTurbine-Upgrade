param(
    [Parameter(Mandatory = $true)]
    [string]$Account,
    [string]$Vdf = (Join-Path $PSScriptRoot "workshop.vdf"),
    [string]$SteamCmd = "E:\steamcmd\steamcmd.exe"
)

# 本脚本只负责把已经打好的包交给 steamcmd，不会修改 mod 内容。
# 首次使用前请先在命令行手动跑一次 steamcmd 完成登录与 Steam Guard 验证：
#   E:\steamcmd\steamcmd.exe
#   Steam> login <账号>
#   Steam> quit

if (-not (Test-Path $SteamCmd)) { throw "找不到 steamcmd：$SteamCmd" }
if (-not (Test-Path $Vdf)) { throw "找不到 vdf：$Vdf" }

$content = (Select-String -Path $Vdf -Pattern '"contentfolder"\s+"(.+?)"').Matches[0].Groups[1].Value.Replace("\\\\", "\")
if (-not (Test-Path $content)) { throw "contentfolder 不存在：$content（先跑 dotnet build -c Release）" }

& $SteamCmd "+login" $Account "+workshop_build_item" $Vdf "+quit"
