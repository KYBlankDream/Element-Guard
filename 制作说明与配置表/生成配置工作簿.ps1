$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$outFile = Join-Path $PSScriptRoot 'ElementGuard_制作与配置工作簿.xlsx'
$sheets = [System.Collections.Generic.List[object]]::new()

function Add-Sheet($name, $rows) {
    $script:sheets.Add([pscustomobject]@{Name=$name; Rows=$rows})
}
function Read-Json($name) {
    Get-Content -Raw -Encoding UTF8 (Join-Path $root ('Assets\StreamingAssets\' + $name)) | ConvertFrom-Json
}

$items = Read-Json 'ItemData.json'
$itemRows = [System.Collections.Generic.List[object[]]]::new()
$itemRows.Add(@('ID','名称','类型页签值','攻击模式值','等级数','元素路线数','预制体资源路径','图集路径','精灵名','说明'))
foreach($it in $items.itemList) {
    $itemRows.Add(@($it.itemId,$it.itemName,$it.tab,$it.atkWallAttackMode,$it.lvInfoList.Count,$it.elementInfoList.Count,$it.objPath,$it.atlasPath,$it.spriteName,$it.itemDescription))
}
Add-Sheet '当前道具总览' $itemRows

$levelRows = [System.Collections.Generic.List[object[]]]::new()
$levelRows.Add(@('道具ID','单位名称','路线','元素','等级','生命','攻击力字段','攻速字段','最大攻速','攻击范围','购买费用','出售费用','攻击类型标记','弹体资源名','射程/范围参数','穿透数量','弹射次数','弹射范围','连击次数','连击间隔'))
foreach($it in $items.itemList) {
 foreach($lv in $it.lvInfoList) {
  $route=if($lv.element -eq 0){'普通'}else{'普通'}
  $elementName='无'
  $levelRows.Add(@($it.itemId,$it.itemName,$route,$elementName,$lv.lvId,$lv.hp,$lv.atk,$lv.atkSpeed,$lv.maxAtkSpeed,$lv.atkDis,$lv.buyMoney,$lv.sellMoney,$lv.attackType,$lv.shootObjInfo.resName,$lv.radiusAtkRadius,$lv.penetrationNum,$lv.catapultNum,$lv.catapultRadius,$lv.comboNum,$lv.comboIntervalTime))
 }
 foreach($el in $it.elementInfoList) {
  foreach($lv in $el.lvInfoList) {
   $levelRows.Add(@($it.itemId,$it.itemName,'元素增量',$el.element,$lv.lvId,$lv.hp,$lv.atk,$lv.atkSpeed,$lv.maxAtkSpeed,$lv.atkDis,$lv.buyMoney,$lv.sellMoney,$lv.attackType,$lv.shootObjInfo.resName,$lv.radiusAtkRadius,$lv.penetrationNum,$lv.catapultNum,$lv.catapultRadius,$lv.comboNum,$lv.comboIntervalTime))
  }
 }
}
Add-Sheet '当前等级数据' $levelRows

$skillData=Read-Json 'SkillData.json'
$skillRows=[System.Collections.Generic.List[object[]]]::new()
$skillRows.Add(@('技能ID','技能名称','运行时脚本类','主动/被动值','触发时机值','自动释放','冷却秒','魔力消耗','Buff ID列表','效果类型值','范围','持续秒','间隔秒','概率触发','触发概率','描述'))
foreach($s in $skillData.skillInfoList){$skillRows.Add(@($s.id,$s.skillName,($s.runtimeSkillClassNameList -join ', '),$s.skillType,$s.skillTriggerType,$s.isAuto,$s.coolTime,$s.mp,($s.buffIdList -join ', '),$s.skillEffectType,$s.radius,$s.duration,$s.damageIntervalTime,$s.isProbabilityTrigger,$s.triggerProbability,$s.description))}
Add-Sheet '当前技能总览' $skillRows

$monster=Read-Json 'MonsterData.json'
$monsterRows=[System.Collections.Generic.List[object[]]]::new()
$monsterRows.Add(@('ID','名称','敌人类型值','移动速度','生命','攻击力','攻速','最大攻速','防御','攻击距离','攻击类型值','资源名','购买费用','击杀收益','说明'))
foreach($m in $monster.monsterInfoList){$monsterRows.Add(@($m.id,$m.characterName,$m.monsterType,$m.moveSpeed,$m.hp,$m.atk,$m.atkSpeed,$m.maxAtkSpeed,$m.def,$m.atkDis,$m.atkType,$m.resName,$m.buyMoney,$m.sellMoney,$m.description))}
Add-Sheet '当前敌人总览' $monsterRows

$shoot=Read-Json 'ShootObjData.json'
$shootRows=[System.Collections.Generic.List[object[]]]::new();$shootRows.Add(@('ID','资源名','飞行速度','音效名'))
foreach($o in $shoot.shootObjInfoList){$shootRows.Add(@($o.id,$o.resName,$o.flySpeed,$o.soundName))}
Add-Sheet '当前弹体总览' $shootRows

$lev=Read-Json 'LevelData.json';$levelConfigRows=[System.Collections.Generic.List[object[]]]::new();$levelConfigRows.Add(@('关卡ID','关卡名','网格X','网格Z','入口坐标(JSON)','终点坐标(JSON)','玩家起点(JSON)','初始生命','初始金币','初始魔力','相机位置XYZ','相机旋转XYZ'))
foreach($l in $lev.levelList){$levelConfigRows.Add(@($l.id,$l.levelName,$l.gridX,$l.gridZ,(ConvertTo-Json -Compress $l.startPosList),(ConvertTo-Json -Compress $l.endPos),(ConvertTo-Json -Compress $l.playerBeginPos),$l.startHp,$l.startMoney,$l.startMp,"$($l.cameraPosX),$($l.cameraPosY),$($l.cameraPosZ)","$($l.cameraRotateX),$($l.cameraRotateY),$($l.cameraRotateZ)"))}
Add-Sheet '当前关卡总览' $levelConfigRows

Add-Sheet '单位等级模板' @(
 @('单位ID','单位名称','等级','生命设计值','攻击力初始/增量','攻速初始/增量','攻击范围初始/增量','防御设计值','移速设计值','购买费用','攻击方式','弹体资源','本级目标最终攻击','本级目标最终攻速','备注'),
 @('示例','西瓜投手',1,'填写初值','初始值','初始值','初始值','按实现确认','按实现确认','', '范围','', '计算后填写','计算后填写','1级写基础值'),
 @('示例','西瓜投手',2,'填写/核实','本级增加量','本级增加量','本级增加量','按实现确认','按实现确认','', '范围','', '基础+1至本级累计','基础+1至本级累计','填0表示不增加'),
 @('','',3,'','','','','','','','','','','',''),
 @('','',4,'','','','','','','','','','','',''),
 @('','',5,'','','','','','','','','','','','')
)
Add-Sheet '元素成长模板' @(
 @('单位ID','单位名称','元素','等级','额外生命','额外攻击','额外攻速','额外范围','技能ID','技能名','说明'),
 @('示例','西瓜投手','火',1,0,0,0,0,'','填写技能','元素路线每级填写额外增量'),
 @('示例','西瓜投手','火',2,0,0,0,0,'','填写技能','叠加在普通路线累计值上'),
 @('','西瓜投手','火',3,'','','','','','',''),
 @('','西瓜投手','火',4,'','','','','','',''),
 @('','西瓜投手','火',5,'','','','','','','')
)
Add-Sheet '技能Buff模板' @(
 @('单位名称','路线','等级','技能ID','技能名称','触发时机','脚本类名','Buff ID','属性键','数值','百分比?','最大/当前基数','最大层数','持续秒','间隔秒','永久?','刷新/叠层规则','验收标准'),
 @('西瓜投手','普通',1,'','减速','命中后','MoveSpeedDownSkill','','CurrentMoveSpeed','','是','依Buff实现','1','3','0','否','刷新/按设计','目标移速下降且到期恢复'),
 @('西瓜投手','普通',4,'','破甲','命中后','BreakDefSkill','','CurrentDef','','是','最大值/按实现','1','3','0','否','刷新/按设计','防御降低且实际受伤增加'),
 @('','火元素',2,'','填写技能','','','','','','','','','','','','',''),
 @('','',3,'','','','','','','','','','','','','','','')
)
Add-Sheet '关卡波次模板' @(
 @('关卡ID','关卡名','入口编号','波次','敌人ID','敌人名称','数量','首波等待秒','波间隔秒','同波生成间隔秒','路径/地图备注','目标难度/验收'),
 @('1','白桦森林','1','1','','','','','','','',''),
 @('1','白桦森林','1','2','','','','','','','',''),
 @('','','','','','','','','','','','')
)
Add-Sheet '填写说明与枚举' @(
 @('主题','说明'),
 @('数据状态','“当前”页是从 StreamingAssets JSON 读取的快照；模板页仅用于设计记录。'),
 @('实时配置','DataMgr 当前直接读取 Assets/StreamingAssets 下 JSON；这些 Excel 不会自动回写游戏。'),
 @('普通升级','1级填初始值，后续等级在编辑器明确支持的属性上填写本级增量。'),
 @('元素升级','元素等级填写额外增量，叠加到普通路线属性；元素1级也按编辑器提示填增量。'),
 @('百分比','0.2 通常代表20%；实际基数和正负方向请核实对应Buff实现。'),
 @('技能脚本','技能定义里的运行时类名必须有类实现且在 SkillRuntimeFactory 中可创建。'),
 @('触发时机值','枚举值需查 Consts.cs 的 E_SkillTriggerType；不要仅凭数字猜含义。'),
 @('攻击方式','攻击类型是位标记组合；范围/穿透/弹射/连击还需命中代码支持并填写对应参数。'),
 @('保存流程','先用模板设计，再用 Unity 编辑器写入 JSON，重开窗口确认保存，试玩后回填验收状态。'),
 @('验收最低项','属性面板、实际伤害/攻速、Buff叠层与到期、敌人死亡UI、波次与路径都需在运行中核验。')
)

function Col-Name([int]$n) { $s=''; while($n -gt 0){$r=($n-1)%26;$s=[char](65+$r)+$s;$n=[math]::Floor(($n-1)/26)}; $s }
function Xml-Escape([string]$s){[System.Security.SecurityElement]::Escape($s)}
function Write-Text([string]$path,[string]$content){[System.IO.File]::WriteAllText($path,$content,[System.Text.UTF8Encoding]::new($false))}
$temp=Join-Path $PSScriptRoot '.xlsx_package_tmp'
if(Test-Path $temp){Remove-Item -LiteralPath $temp -Recurse -Force}
New-Item -ItemType Directory -Path $temp | Out-Null
New-Item -ItemType Directory -Path (Join-Path $temp '_rels') | Out-Null
New-Item -ItemType Directory -Path (Join-Path $temp 'xl\_rels') -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $temp 'xl\worksheets') -Force | Out-Null
$ct='<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>'
$wbSheets='';$rels='';$sheetId=1
foreach($sh in $sheets){$ct+="<Override PartName=`"/xl/worksheets/sheet$sheetId.xml`" ContentType=`"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml`"/>";$wbSheets+="<sheet name=`"$(Xml-Escape $sh.Name)`" sheetId=`"$sheetId`" r:id=`"rId$sheetId`"/>";$rels+="<Relationship Id=`"rId$sheetId`" Type=`"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet`" Target=`"worksheets/sheet$sheetId.xml`"/>";$sheetId++}
$ct+='</Types>'
Write-Text (Join-Path $temp '[Content_Types].xml') $ct
Write-Text (Join-Path $temp '_rels\.rels') '<?xml version="1.0" encoding="UTF-8"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>'
Write-Text (Join-Path $temp 'xl\workbook.xml') "<?xml version=`"1.0`" encoding=`"UTF-8`"?><workbook xmlns=`"http://schemas.openxmlformats.org/spreadsheetml/2006/main`" xmlns:r=`"http://schemas.openxmlformats.org/officeDocument/2006/relationships`"><sheets>$wbSheets</sheets></workbook>"
Write-Text (Join-Path $temp 'xl\_rels\workbook.xml.rels') "<?xml version=`"1.0`" encoding=`"UTF-8`"?><Relationships xmlns=`"http://schemas.openxmlformats.org/package/2006/relationships`">$rels<Relationship Id=`"rId$sheetId`" Type=`"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles`" Target=`"styles.xml`"/></Relationships>"
$styles='<?xml version="1.0" encoding="UTF-8"?><styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><fonts count="2"><font><sz val="11"/><name val="等线"/></font><font><b/><color rgb="FFFFFFFF"/><sz val="11"/><name val="等线"/></font></fonts><fills count="3"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill><fill><patternFill patternType="solid"><fgColor rgb="FF1F4E78"/><bgColor indexed="64"/></patternFill></fill></fills><borders count="1"><border><left/><right/><top/><bottom/><diagonal/></border></borders><cellStyleXfs count="1"><xf numFmtId="0" fontId="0" fillId="0" borderId="0"/></cellStyleXfs><cellXfs count="2"><xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/><xf numFmtId="0" fontId="1" fillId="2" borderId="0" xfId="0" applyAlignment="1"><alignment vertical="center" wrapText="1"/></xf></cellXfs></styleSheet>'
Write-Text (Join-Path $temp 'xl\styles.xml') $styles
$i=1
foreach($sh in $sheets){
 $xml=[System.Text.StringBuilder]::new();[void]$xml.Append('<?xml version="1.0" encoding="UTF-8"?><worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><sheetViews><sheetView workbookViewId="0"><pane ySplit="1" topLeftCell="A2" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews><sheetFormatPr defaultRowHeight="20"/><sheetData>')
 $rowNum=1
 foreach($row in $sh.Rows){[void]$xml.Append("<row r=`"$rowNum`">");$col=1;foreach($val in $row){$ref=(Col-Name $col)+$rowNum;$text=Xml-Escape ([string]$val);$style=if($rowNum -eq 1){' s="1"'}else{''};[void]$xml.Append("<c r=`"$ref`" t=`"inlineStr`"$style><is><t xml:space=`"preserve`">$text</t></is></c>");$col++};[void]$xml.Append('</row>');$rowNum++}
 [void]$xml.Append('</sheetData>')
 $lastCol=Col-Name $sh.Rows[0].Count;$lastRow=$sh.Rows.Count
 if($lastRow -gt 1){[void]$xml.Append("<autoFilter ref=`"A1:${lastCol}${lastRow}`"/>")}
 [void]$xml.Append('</worksheet>')
 Write-Text (Join-Path $temp "xl\worksheets\sheet$i.xml") $xml.ToString();$i++
}
if(Test-Path $outFile){Remove-Item -LiteralPath $outFile -Force}
[System.IO.Compression.ZipFile]::CreateFromDirectory($temp,$outFile)
Remove-Item -LiteralPath $temp -Recurse -Force
Write-Output "Created $outFile with $($sheets.Count) worksheets"
