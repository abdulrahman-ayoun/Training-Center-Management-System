export function verify(check,data,vars){
 switch(check){
 case 'search':return data.some(x=>x.id==vars.student) && data.every(x=>x.name.includes(vars.run));
 case 'filter':return data.some(x=>x.id==vars.student) && data.every(x=>x.major==='Software Engineering');
 case 'age':return data.age===23;
 case 'duplicate':return data.message==='Student already enrolled.';
 case 'full':return data.message==='Course is full.';
 case 'one':return data.length===1;
 case 'empty':return data.length===0;
 case 'count':return data.registeredStudentCount===1 && data.instructorId==vars.teacher;
 default:return !check;
 }
}
