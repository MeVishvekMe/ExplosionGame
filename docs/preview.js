// Offline screen examples only. No Unity connection or saved data.
const stage=document.getElementById('stage'), viewport=document.getElementById('viewport');
function fit(){stage.style.transform='scale('+viewport.clientWidth/960+')'}
new ResizeObserver(fit).observe(viewport);
fit();
const icons={
  wake:'M4 19h16M6 16a6 6 0 0 1 12 0ZM12 3v3M3 6l2 2M21 6l-2 2',
  quick:'M20 10a8 8 0 1 0 0 5M20 4v6h-6M12 8v5l3 1',
  return:'M4 10h10a6 6 0 0 1 0 12M10 4l-6 6 6 6M15 4h5',
  plate:'M12 2l9 4v6q0 6-9 10-9-4-9-10V6zM8 12l3 3 5-6',
  pause:'M8 5v14M16 5v14',play:'M6 3l14 9-14 9z',heart:'M12 21L3 12C-2 4 8 1 12 7c4-6 14-3 9 5Z',
  dash:'M3 5l7 7-7 7M12 5l7 7-7 7',slash:'M3 18Q5 3 22 2Q9 7 8 18ZM3 22l4-4'
};
const icon=id=>'<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="'+icons[id]+'"/></svg>';
function actor(name,x,y,w,r){
  return '<img alt="" class="actor" src="../Assets/Sprites/'+name+'.png" style="left:'+x+'px;top:'+y+'px;width:'+w+'px;--r:'+r+'deg">'
}
const art=home=>home?
  '<div class="orbit"></div>'+actor('BigBig',787,208,201,-9)+actor('Enemy1',565,148,77,153)+actor('Enemy1',815,398,57,-78)+actor('Player',580,366,132,46)+actor('Pistol',648,305,22,46)+
  '<svg class="scene" viewBox="0 0 960 540"><path d="M670 282l12-12m10-10 8-8M720 216v-18m0 66v-12m-14-21h-20m50 0h20m-26-11 12-12m-34 12-12-12m36 36 12 12" stroke="#ffcf40" stroke-width="5" stroke-linecap="round"/></svg>':
  '<div class="grid"></div>'+actor('Enemy1',295,174,46,125)+actor('Enemy1',241,249,42,89)+actor('Enemy1',601,394,50,-43)+actor('BigBig',747,192,91,-12)+actor('Player',480,270,54,72)+actor('Pistol',517,258,10,72)+
  '<svg class="scene" viewBox="0 0 960 540" fill="none" stroke-linecap="round"><path d="M531 253l14-4m48-15 14-4" stroke="#ffcf40" stroke-width="5"/><path d="M443 275l-34 5m36 4-18 4m15-21-15 1" stroke="#60e6ef" stroke-width="3"/><circle cx="618" cy="225" r="11" stroke="#fffaf0" stroke-width="2"/><circle cx="618" cy="225" r="2" fill="#fffaf0"/><circle cx="716" cy="208" r="23" stroke="#ff7175" stroke-width="3" stroke-dasharray="9 6"/></svg>';
const btn=(view,label,primary=false)=>'<button class="'+(primary?'primary':'')+'" data-view="'+view+'">'+label+'</button>';
const cards=[
  ['wake','Movement','Wake Mine','Leave a mine where your dash starts. It hits nearby enemies once.','Radius 4'],
  ['quick','Guns','Quick Hands','Cut reload time by 35% in total. Your pistol reloads in 0.65 s.','20% → 35%'],
  ['plate','Defense','Blast Plate','Block the first damaging hit of each wave.','1 block per wave']
];
let screenName='',originView='Home',picked=null;
const defaults={Master:50,Music:25,Effects:75,'Render scale':100,'Mute all':false,'Camera shake':true,Bloom:true,Vignette:true};
const settings={...defaults};
const items=()=>['return','quick',...(picked && picked[0]!=='quick'?[picked[0]]:[])].map(icon).join('')+(picked?.[0]==='quick'?' II':'');
function show(view){
  if(view==='Controls'||view==='Settings')originView=screenName;
  screenName=view;
  let content='',note='';
  const modal=body=>art(false)+'<div class="center">'+body+'</div>';
  const back=()=>btn(originView,'Back');
  if(view==='Home'){
    note='Interactive design reference · Start run opens a sample mid-run HUD.';
    content=art(true)+'<div class="home"><h1>BLAST<br><span>n DASH</span></h1><p class="hint">12 waves, then a boss. Rescues cost up to 10 points and end at 10:00.</p>'+btn('Arena',icon('play')+' &nbsp; Start run',true)+'<div class="row">'+btn('Controls','Controls')+btn('Settings','Settings')+'</div><div class="row record"><b class="tag gold">Best score</b><b>428</b></div></div>';
  }else if(view==='Arena'){
    note=picked?picked[2]+' equipped. Open Pause to inspect the build.':'Select the item icons below the player to preview the next draft.';
    const dots=[[14,32],[36,47],[64,68],[80,14],[51,48]].map(([x,y],i)=>'<i class="dot" style="left:'+x+'%;top:'+y+'%;'+(i===4?'background:var(--cyan);border-radius:1px':'')+'"></i>').join('');
    content=art(false)+'<div class="box" style="left:18px;top:18px"><div class="row"><span class="red">'+icon('heart')+'</span><strong>'+(picked?82:74)+' / 100</strong></div><div class="track"><i style="width:'+(picked?82:74)+'%"></i></div></div>'+
    '<div class="box time"><div class="tag cyan">'+(picked?'Rush 05':'Wave 04')+' / 12</div><strong>'+(picked?'03:42':'03:28')+'</strong> &nbsp; <span class="hint">'+(picked?'1:03':'0:12')+' left</span></div>'+
    '<button aria-label="Pause" class="pause" data-view="Pause">'+icon('pause')+'</button><div class="box map">'+dots+'</div>'+
    '<div class="box" style="bottom:18px;left:18px"><div class="tag cyan">Pistol &nbsp; · &nbsp; 1</div><strong>4 / 6</strong> &nbsp; <span class="hint">R &nbsp; Reload</span></div>'+
    '<button class="slots" aria-label="Preview draft" data-view="Draft">'+items()+'</button>'+
    '<div class="box row" style="bottom:18px;right:18px"><span class="cyan">'+icon('dash')+'</span><div class="cool"><b>Dash</b><span class="cyan">Ready</span></div>'+icon('slash')+'<div class="cool"><b>F · 0.3s</b><div class="track"><i style="width:55%"></i></div></div></div>'+
    '<div class="box hint" style="left:18px;top:98px">Score &nbsp; <b>106</b> &nbsp; · &nbsp; Rescue on</div>';
  }else if(view==='Draft'){
    note='Choose one card. Reopening the example lets you compare a different pick.';
    content=modal('<b class="tag gold">Wave 04 clear &nbsp; / &nbsp; +8 HP</b><h2>Choose one item</h2><div class="row choices">'+cards.map(([id,group,title,desc,stat],i)=>'<button class="card" data-pick="'+i+'"><span class="row">'+icon(id)+'<span class="tag cyan">'+group+'</span></span><strong>'+title+(i===1?' II':'')+'</strong><span class="hint">'+desc+'</span><span class="tag gold">'+stat+'</span></button>').join('')+'</div><div class="hint">Pick 3 of 7 &nbsp; · &nbsp; Click a card or use arrows and Enter &nbsp; · &nbsp; Combat paused</div>');
  }else if(view==='Pause'){
    note='Use Esc or P to return to the arena.';
    content=modal('<span class="tag cyan">Wave '+(picked?'05':'04')+' &nbsp; / &nbsp; Rescue available until 10:00</span><h2>Paused</h2><div class="row cyan">'+items()+'</div><p>Return Fire &nbsp; · &nbsp; Quick Hands'+(picked?(picked[0]==='quick'?' II':' &nbsp; · &nbsp; '+picked[2]):'')+'</p>'+btn('Arena','Resume',true)+'<div class="row">'+btn('Controls','Controls')+btn('Settings','Settings')+'</div>'+btn('Home','Main menu'));
  }else if(view==='Results'){
    note='Sample victory · This study ends at the choice to bank or go endless.';
    content=modal('<b class="tag gold">BigBig defeated &nbsp; / &nbsp; Clean run</b><h2>Arena clear!</h2><div class="summary">'+[['Time','13:06'],['Score','382'],['Best','428']].map(([k,v])=>'<div><span class="tag cyan">'+k+'</span><b>'+v+'</b></div>').join('')+'</div><p class="hint">Seed 6104 &nbsp; · &nbsp; Wake Mine II, Slipstream, Buckshot II, Field Kit, Wide Arc</p>'+btn('Endless','Go endless',true)+btn('Home','Bank & finish'));
  }else if(view==='Endless'){
    note='Endless continues with the same build in the proposed game.';
    content=modal('<b class="tag gold">Wave 13</b><h2>Endless begins</h2><p>Keep your build. Your clear is saved.</p>'+btn('Results','Back to results',true));
  }else if(view==='Controls'){
    content=modal('<h2>Controls</h2><div class="list">'+[['Move','WASD / Arrows'],['Aim and fire','Hold left click'],['Dash','Right click / Space'],['Slash and block','F'],['Pistol / Shotgun','1 / 2'],['Reload','R'],['Pause','Esc / P'],['Choose item','Click / Arrows + Enter']].map(([a,b])=>'<div>'+a+'<b>'+b+'</b></div>').join('')+'</div><span class="hint">Every kill restores your dash. Slash incoming shots to block them.</span>'+back());
  }else if(view==='Settings'){
    note='Example settings only. These values never change your game.';
    content=modal('<h2>Settings</h2><div class="list">'+Object.entries(settings).map(([k,v])=>'<label>'+k+'<span class="row">'+(typeof v==='boolean'?'<input data-setting="'+k+'" type="checkbox" '+(v?'checked':'')+'>':'<input data-setting="'+k+'" type="range" min="'+(k==='Render scale'?50:0)+'" max="100" value="'+v+'"><b>'+v+'%</b>')+'</span></label>').join('')+'</div>'+back());
  }
  stage.innerHTML=content;
  document.getElementById('note').textContent=note;
  document.querySelectorAll('nav button').forEach(b=>b.setAttribute('aria-pressed',b.dataset.view===view));
  (stage.querySelector('.primary,.card')||stage.querySelector('button'))?.focus({preventScroll:true});
}
document.addEventListener('click',e=>{
  const b=e.target.closest('button');if(!b)return;
  if(b.id==='reset'){picked=null;Object.assign(settings,defaults);show('Home')}
  else if(b.dataset.pick!==undefined){picked=cards[+b.dataset.pick];show('Arena')}
  else if(b.dataset.view){if(b.dataset.view==='Home')picked=null;show(b.dataset.view)}
});
stage.oninput=e=>{
  const el=e.target;
  settings[el.dataset.setting]=el.type==='checkbox'?el.checked:+el.value;
  if(el.type==='range')el.nextElementSibling.textContent=el.value+'%';
};
document.addEventListener('keydown',e=>{
  if(e.repeat&&['Enter',' ','Escape','p','P'].includes(e.key)){e.preventDefault();return}
  if(screenName==='Draft'&&['ArrowLeft','ArrowRight'].includes(e.key)){
    e.preventDefault();const all=[...stage.querySelectorAll('.card')];
    all[(all.indexOf(document.activeElement)+(e.key==='ArrowLeft'?2:1))%3].focus();
  }
  if(['Escape','p','P'].includes(e.key)){
    if(screenName==='Arena')show('Pause');
    else if(screenName==='Pause')show('Arena');
    else if(['Settings','Controls'].includes(screenName))show(originView);
  }
});
show(['Arena','Draft','Pause','Results'].includes(location.hash.slice(1))?location.hash.slice(1):'Home');
