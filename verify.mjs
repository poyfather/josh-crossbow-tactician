import { readFileSync as read } from 'node:fs'
import assert from 'node:assert/strict'
import vm from 'node:vm'
const bytes = name => read(new URL(name,import.meta.url))
const html = bytes('Josh.html').toString()
const elements = new Map()
function element(id) {
  if (!elements.has(id)) elements.set(id,{id,value:'',append(){},setAttribute(){},classList:{toggle(){}}})
  return elements.get(id)
}
const controls = ['lv','extra','trial','price','cash','notes'].map(element)
element('lv').value='25'
element('trial').value='2'
const doc = {getElementById:element,createElement:element,querySelectorAll:s=>s.startsWith('input')?controls:[]}
const ctx = vm.createContext({document:doc,assert,element,bytes})
vm.runInContext(html.split('<script>')[1].split('</script>')[0],ctx)
vm.runInContext(String.raw`
assert.equal(n,24)
assert.equal(path[n+1][1],'Hard to Kill')
assert.equal(ascend[1][1],'Suppressing Fire')
assert.equal(path.length,124)
assert.equal(new Set(path.map(x=>x[0])).size,path.length)
for (let i=1;i<path.length;i++) assert(path.slice(0,i).some(x=>path[i][6].includes(x[0])))
for(let i=25;i<=100;i++){
  $('lv').value=i
  render()
  assert.equal(n,i-1)
}
$('extra').value=24
render()
assert.equal(n,123)
assert.equal(Object.keys(files).length,7)
for(const [name,data] of Object.entries(files))assert.equal(bytes(name).toString('base64'),data)
let last=[]
for(const [tag,p,t] of [['25',24,2],['40',39,4],['60',59,6],['80',79,8],['100',99,8],['100-plus',123,8]]){
  const plan=JSON.parse(bytes('Josh-'+tag+'.build'))
  assert.equal(plan.ascendancy,'Mercenary1')
  const ids=new Set(plan.passives.map(x=>x.id))
  assert.equal(ids.size,p+t+2)
  assert(last.every(x=>ids.has(x)))
  last=Array.from(ids)
  assert.equal(plan.skills.length,2)
  for(const sk of plan.skills)assert.equal(sk.support_skills.length,2)
}
const sample=[[100,2,4,1,30,12,0,1,900,75,75,75,0],[120,2,4,1,45,12,0,1,820,70,75,75,0]]
sample.forEach((v,i)=>v.forEach((f,k)=>element('g'+i+'x'+k).value=String(f)))
$('cash').value='10'
$('price').value='12'
compare()
assert.equal(calc(0).net,2)
assert.equal(calc(1).net,-3)
for (const s of ['20.0%','-80','Fire short by 5%','Over budget'])assert($('result').textContent.includes(s))
`,ctx)
console.log('Passed 76 levels, route connectivity, six checkpoints, embedded downloads, sample mana, damage, resistance and price checks.')
