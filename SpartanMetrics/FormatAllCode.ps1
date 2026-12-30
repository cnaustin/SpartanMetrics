# ============================================================================
# Script: FormatAllCode.ps1
# Author: Christina Austin
# Date: 12/30/2026
# Description: Enforces all SpartanMetrics C# formatting, brace, blank-line,
#              indentation, and XML documentation standards globally across
#              all non-designer .cs files, then verifies a Release build.
# ============================================================================

param(
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$projDir = Join-Path $scriptDir "SpartanMetrics"
$proj = Join-Path $projDir "SpartanMetrics.csproj"

$allCs = Get-ChildItem -Path $projDir -Filter "*.cs" |
    Where-Object { $_.FullName -notmatch '\\(bin|obj|\.git|\.vs)\\' -and $_.Name -notlike '*.Designer.cs' }

foreach ($file in $allCs) {
    $orig = [System.IO.File]::ReadAllText($file.FullName)
    $txt = $orig -replace "`r?`n", "`r`n"

    # 1. Rejoin any accidentally split variable type + identifier declarations (e.g., "double\r\n\r\nmph =")
    $txt = [regex]::Replace(
        $txt,
        '(?m)^([ \t]*(?:var|int|double|float|decimal|bool|string|char|long|byte|object|[A-Z]\w*(?:<[^>]+>)?\??))[ \t]*\r\n(?:[ \t]*\r\n)*[ \t]*([a-z_]\w*\s*=)',
        '$1 $2'
    )

    # 2. Remove stacked/duplicate XML doc blocks separated by blank lines
    do {
        $prev = $txt
        $txt = [regex]::Replace($txt, '(?m)^[ \t]*///[^\r\n]*\r\n(?:[ \t]*///[^\r\n]*\r\n)*[ \t]*\r\n(?=[ \t]*///)', '')
    } while ($txt -ne $prev)

    # 3. Expand single-line '/// <summary>Text</summary>' into 3-line XML blocks
    $txt = [regex]::Replace($txt, '(?m)^([ \t]*)/// <summary>([^\r\n]+?)</summary>[ \t]*\r?$', "`$1/// <summary>`r`n`$1/// `$2`r`n`$1/// </summary>")

    # 4. Control keyword spacing (if(, for(, foreach(, while(, switch() & inline return split
    $lines = $txt -split "`r`n"
    $pass1 = [System.Collections.Generic.List[string]]::new()

    for ($i = 0; $i -lt $lines.Length; $i++) {
        $ln = $lines[$i]
        $trim = $ln.Trim()

        if (-not $trim.StartsWith("//") -and -not $trim.StartsWith('"')) {
            $ln = [regex]::Replace($ln, '^([^"]*?)\b(if|for|foreach|while|switch)\s+\(', '$1$2(')
            $trim = $ln.Trim()
        }

        if (-not $trim.StartsWith("//") -and
            $ln -match '^([ \t]*)((?:else\s+if|if)\s*\([^\r\n]+\))\s+(return(?:\s+[^\r\n;]+)?;)[ \t]*$') {
            $ind = $Matches[1]; $head = $Matches[2]; $stmt = $Matches[3]
            $pass1.Add("$ind$head")
            $pass1.Add("$ind    $stmt")
            continue
        }

        $pass1.Add($ln)
    }

    # 5. Enforce blank line before /// <summary>, before functions, and before/after if & loops
    $pass2 = [System.Collections.Generic.List[string]]::new()
    $j = 0
    while ($j -lt $pass1.Count) {
        $curr = $pass1[$j]
        $trim = $curr.Trim()

        $isSummary = $trim.StartsWith("/// <summary>")
        $isControlStart = ($trim -match '^(if|for|foreach|while)\s*\(') -or ($trim -match '^do(\s*\{|\s*$)')
        $isFuncHeader = (
            $trim -match '^(?:(?:public|private|internal|protected)\s+)?(?:static\s+|virtual\s+|override\s+|abstract\s+|async\s+|sealed\s+|new\s+|partial\s+|extern\s+)*(?:[\w<>\[\],\?\(\)\.]+\s+)[A-Za-z_]\w*\s*\([^;]*\)\s*(?:where\b[^{=>]+)?(?:\{|=>|$)' -and
            $trim -notmatch '^(?:if|else\s+if|for|foreach|while|switch|catch|using|lock|fixed|return|throw|await|new|var)\b' -and
            $trim -notmatch '=' -and
            $trim -notmatch '^[A-Za-z_]\w*\.[A-Za-z_]\w*\s*\(' -and
            -not $trim.EndsWith(";") -and
            -not $trim.StartsWith("//")
        )

        if (($isSummary -or $isControlStart -or $isFuncHeader) -and $pass2.Count -gt 0) {
            $prevTrim = $pass2[$pass2.Count - 1].Trim()
            if ($prevTrim -ne "" -and
                -not $prevTrim.EndsWith("{") -and
                $prevTrim -ne "else" -and
                -not $prevTrim.StartsWith("///") -and
                -not $prevTrim.StartsWith("//") -and
                -not $prevTrim.StartsWith("/*") -and
                -not $prevTrim.StartsWith("*") -and
                -not $prevTrim.StartsWith("[") -and
                -not $prevTrim.StartsWith("#")) {
                $pass2.Add("")
            }
        }

        $pass2.Add($curr)

        $isControl = ($trim -match '^(else\s+if|if|else|for|foreach|while)\s*(\(|$)') -or ($trim -match '^do(\s*\{|\s*$)')
        if ($isControl) {
            if ($trim.EndsWith("{")) {
                $bDepth = 1
                $j++
                while ($j -lt $pass1.Count -and $bDepth -gt 0) {
                    $bLine = $pass1[$j]
                    $bTrim = $bLine.Trim()
                    $pass2.Add($bLine)
                    $noStr = [regex]::Replace($bTrim, '//.*$|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|''(?:\\.|[^''\\])*''', '')
                    $bDepth += ($noStr.ToCharArray() | Where-Object { $_ -eq '{' }).Count
                    $bDepth -= ($noStr.ToCharArray() | Where-Object { $_ -eq '}' }).Count
                    if ($bDepth -le 0) { break }
                    $j++
                }
            }
            elseif (-not $trim.EndsWith(";") -and $j + 1 -lt $pass1.Count) {
                $j++
                $pass2.Add($pass1[$j])
                while ($pass1[$j].Trim() -notmatch '[;\}][ \t]*$' -and $j + 1 -lt $pass1.Count) {
                    $j++
                    $pass2.Add($pass1[$j])
                }
            }

            if ($j + 1 -lt $pass1.Count) {
                $nextTrim = $pass1[$j + 1].Trim()
                if ($nextTrim -ne "" -and
                    -not $nextTrim.StartsWith("}") -and
                    -not $nextTrim.StartsWith("else") -and
                    -not $nextTrim.StartsWith("//") -and
                    -not $nextTrim.StartsWith("/*")) {
                    $pass2.Add("")
                }
            }
        }

        $j++
    }

    $finalTxt = $pass2 -join "`r`n"

    # 6. No blank lines between consecutive closing braces & collapse 2+ blank lines down to 1
    do {
        $prev = $finalTxt
        $finalTxt = [regex]::Replace($finalTxt, '(?m)^([ \t]*\})[ \t]*\r\n(?:[ \t]*\r\n)+([ \t]*\})', "`$1`r`n`$2")
    } while ($finalTxt -ne $prev)

    $finalTxt = [regex]::Replace($finalTxt, '(?:\r\n[ \t]*){3,}', "`r`n`r`n")

    if ($finalTxt -ne $orig) {
        [System.IO.File]::WriteAllText($file.FullName, $finalTxt, [System.Text.UTF8Encoding]::new($true))
    }
}

# 7. Run Roslyn whitespace formatter last so multi-line expressions and blocks indent cleanly
dotnet format whitespace $proj --verbosity minimal

# 8. Re-apply if(/for(/foreach(/while(/switch( spacing without space after Roslyn pass
foreach ($file in $allCs) {
    $orig = [System.IO.File]::ReadAllText($file.FullName)
    $lines = ($orig -replace "`r?`n", "`r`n") -split "`r`n"
    $changed = $false
    for ($i = 0; $i -lt $lines.Length; $i++) {
        if (-not $lines[$i].TrimStart().StartsWith("//")) {
            $upd = [regex]::Replace($lines[$i], '^([^"]*?)\b(if|for|foreach|while|switch)\s+\(', '$1$2(')
            if ($upd -ne $lines[$i]) { $lines[$i] = $upd; $changed = $true }
        }
    }
    if ($changed) {
        [System.IO.File]::WriteAllText($file.FullName, ($lines -join "`r`n"), [System.Text.UTF8Encoding]::new($true))
    }
}

if (-not $SkipBuild) {
    dotnet build $proj -c Release
}
