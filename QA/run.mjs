import fs from 'node:fs';
import {verify} from './verify.mjs';
const cases=JSON.parse(fs.readFileSync(new URL('./cases.json',import.meta.url)));
const vars={run:Date.now().toString()};
const base='http://localhost:5000/api/';
let available=false;
for(let n=0;n<90;n++){
 try{
  const r=await fetch(base+'students',{signal:AbortSignal.timeout(3000)});
  if(r.ok){available=true;break}
 }catch{}
 await new Promise(resolve=>setTimeout(resolve,1000))
}
if(!available)throw Error('API unavailable. Check the API window.');
const lines=['# Training Center | API results',new Date().toISOString(),'','Automated local HTTP run. Postman screenshots are separate.','','| Scenario | Expected | Actual | Status |','|---|---|---|---|'];
const fill=s=>s.replace(/\{\{(\w+)\}\}/g,(_,k)=>{if(!vars[k])throw Error('Missing '+k);return vars[k]});
let failed=0;
for(const t of cases){
 let actual='Not run',ok=false;
 try{
 const headers={};
 if(t.method!=='GET'&&t.auth!=='no')headers.Authorization='Bearer '+(t.auth==='yes'?fill('{{token}}'):'invalid');
 if(t.body)headers['Content-Type']='application/json';
 const r=await fetch(base+fill(t.path),{method:t.method,headers,body:t.body?fill(JSON.stringify(t.body)):undefined,signal:AbortSignal.timeout(10000)});
 actual='HTTP '+r.status;
 const data=r.status===204?null:await r.json().catch(()=>null);
 ok=r.status===t.status&&verify(t.check,data,vars);
 if(ok&&t.save){vars[t.save]=t.save==='token'?data.token:data.id;ok=!!vars[t.save]}
 if(!ok&&r.status===t.status)actual+=' (content mismatch)';
 }catch(e){actual+=' '+e.message.slice(0,65)}
 if(!ok)failed++;
 lines.push('| '+[t.label,'HTTP '+t.status,actual,ok?'Passed':'Failed'].join(' | ')+' |');
 console.log(lines.at(-1))
}
fs.writeFileSync(new URL('./Results.md',import.meta.url),lines.join('\n')+'\n');
console.log(cases.length-failed,'of',cases.length,'passed. See QA/Results.md');
process.exitCode=failed?1:0;
