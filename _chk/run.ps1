. ./_chk/ui.ps1
mkdir -Force C:\ders|Out-Null; 'x'|sc "C:\ders\ders1.txt"; 'y'|sc "C:\ders\ders2.txt"
$p=Start-App (gi Logbook/bin/Release/*/Logbook.exe).FullName; $w=Win $p; [M]::ShowWindow($p.MainWindowHandle,3)|Out-Null; Top $p; Start-Sleep 1; Shot start
$r=Find $w 'rBtn_main_teacher' 'id'; ClickAt $r; Press (Find $w 'btn_edit' 'id'); Start-Sleep 1; Shot edit
SetVal (Find $w 'tBox_Content' 'id') 'WPF'; Press (Find $w 'btn_save' 'id'); Start-Sleep 1
$b=Find $w 'btn_add_material' 'id'; Check $b.Current.IsEnabled 'button enabled'; "button at $($b.Current.BoundingRectangle) offscreen $($b.Current.IsOffscreen)"; ClickAt $b; Start-Sleep 2; Shot dialog
Keys ('"'+"C:\ders\ders1.txt"+'" "'+"C:\ders\ders2.txt"+'"'); Keys '{ENTER}'; Start-Sleep 2; $n=(Find $w 'btn_add_material' 'id').Current.Name; Check ($n -like '*(2)*') "button text: $n"
ClickAt (Find $w 'btn_add_material' 'id'); Start-Sleep 1; Shot list; "windows: "+((PWins $p|%{$_.Current.Name}) -join '; '); Check ($null -ne (Find $AE::RootElement 'ders1.txt')) 'list shows file'; Check (!$p.HasExited) 'still running'; Done
