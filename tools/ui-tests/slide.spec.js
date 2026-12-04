const {test,expect}=require('@playwright/test');

const pages=['a','b','c'].map(id=>({id,title:id.toUpperCase(),widgets:[{id:'n'+id,type:'note',x:0,y:0,w:12,h:6,options:{text:id}}]}));
async function show(page,display,extra={}){
  await page.goto('/panel/style.css');
  await page.evaluate(([display,extra,pages])=>{
    localStorage.clear();
    localStorage.setItem('pb-demo-config',JSON.stringify({night:{enabled:false},shortcuts:[],display:{idleReturnSec:0,touchGraceSec:3,...display},pages:pages.map((p,i)=>({...p,...(extra[i]||{})}))}));
  },[display,extra,pages]);
  await page.goto('/panel/');
  await expect(page.locator('.page')).toHaveCount(3);
}
const at=page=>page.evaluate(()=>Math.round(document.getElementById('pager').scrollLeft/innerWidth));

test('auto-slide goes round the pages after the set seconds and waits after a touch',async({page})=>{
  await page.clock.install({time:new Date('2026-01-01T12:00:00Z')});
  await show(page,{slideSec:5});
  await page.clock.pauseAt(new Date('2026-01-01T12:01:00Z'));
  await page.clock.runFor(2000);expect(await at(page)).toBe(0);
  await page.clock.runFor(4000);await expect.poll(()=>at(page)).toBe(1);
  await page.clock.runFor(6000);await expect.poll(()=>at(page)).toBe(2);
  await page.clock.runFor(6000);await expect.poll(()=>at(page)).toBe(0); // round again
  // a touch holds it for the grace period
  await page.mouse.click(50,50);
  await page.clock.runFor(5200);expect(await at(page)).toBe(0);
  await page.clock.runFor(4000);await expect.poll(()=>at(page)).toBe(1);
});

test('auto-slide is off by default and a page can stay put or take its own time',async({page})=>{
  await page.clock.install({time:new Date('2026-01-01T12:00:00Z')});
  await show(page,{});
  await page.clock.pauseAt(new Date('2026-01-01T12:01:00Z'));
  await page.clock.runFor(60_000);expect(await at(page)).toBe(0);
  await show(page,{slideSec:5},[{slideSec:0}]); // page A: stay
  await page.clock.pauseAt(new Date('2026-01-01T12:03:00Z'));
  await page.clock.runFor(60_000);expect(await at(page)).toBe(0);
});
