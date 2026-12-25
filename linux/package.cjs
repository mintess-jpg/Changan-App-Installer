// Portable cross-host build with explicit POSIX permissions.
const fs=require('fs'),z=require('zlib'),path=require('path')
process.chdir(__dirname)
const base='Changan735-linux-x64',out=process.env.CHANGAN_DIST_DIR||'dist/'
fs.mkdirSync(out,{recursive:true})
const now=Math.floor(Date.now()/1000)
const oct=(x,n)=>x.toString(8).padStart(n-1,'0')+'\0'
function archive(entries){
 const chunks=[]
 for(const [name,content,mode=0o644] of entries){
   const dir=content===null, b=Buffer.from(content??''),h=Buffer.alloc(512)
   if(Buffer.byteLength(name)>99)throw Error(name)
   h.write(name);h.write(oct(mode,8),100);h.write(oct(0,8),108);h.write(oct(0,8),116)
   h.write(oct(b.length,12),124);h.write(oct(now,12),136);h.fill(32,148,156)
   h.write(dir?'5':'0',156);h.write('ustar\0'+'00',257);h.write('root',265);h.write('root',297)
   h.write(oct(h.reduce((a,v)=>a+v,0),7)+' ',148)
   chunks.push(h,b,Buffer.alloc((512-b.length%512)%512))
 }
 return z.gzipSync(Buffer.concat([...chunks,Buffer.alloc(1024)]),{level:6})
}
function tree(dir,prefix=''){
 let files=[]
 for(const f of fs.readdirSync(dir,{withFileTypes:true})){
  let file=path.join(dir,f.name),name=prefix+f.name
  if(f.isDirectory()){files.push([name+'/',null,0o755],...tree(file,name+'/'));continue}
  if(!f.isFile()||/\.pdb$|settings\.json|\.cs$/.test(name))throw Error(name)
  files.push([name,fs.readFileSync(file),f.name==='Changan735'?0o755:0o644])
 }
 return files
}
const files=tree(process.env.CHANGAN_PUBLISH_DIR||'portable')
for(const n of ['Changan735','Changan735.dll','cert.jks','logo.png','libcoreclr.so','libSkiaSharp.so','Avalonia.X11.dll','libHarfBuzzSharp.so','assets/A05.png'])if(!files.some(x=>x[0]===n))throw Error(n)
for(const [n,b] of files)if(n==='Changan735'||n.endsWith('.so')){
 if(b.readUInt32BE(0)!==0x7f454c46||b.readUInt16LE(18)!==62)throw Error('Not x64 '+n)
}
if(files.filter(x=>x[0].startsWith('assets/trace')).length!==35)throw Error('Missing sketches')
function read(n){return fs.readFileSync(n,'utf8').replace(/^\uFEFF/,'').replace(/\r/g,'')}
const docs=[['LICENSE',read('../LICENSE')],['README.txt',read('README.txt')],['vehicle-sources.txt',read('../references/vehicle-sources.txt')]]
const portable=[[base+'/',null,0o755],...[...files,...docs].map(([n,b,m])=>[base+'/'+n,b,n==='cert.jks'?0o600:m]),[base+'/start.sh',read('start.sh'),0o755]]
fs.writeFileSync(out+base+'.tar.gz',archive(portable))
const data=archive([['./opt/',null,0o755],['./opt/changan735/',null,0o755],...[...files,...docs].map(([n,b,m])=>['./opt/changan735/'+n,b,m]),['./usr/share/applications/changan735.desktop',read('changan735.desktop')],['./usr/bin/changan735','#!/bin/sh\nexec /opt/changan735/Changan735 "$@"\n',0o755]])
const control=archive([['./control',read('control')+'\n']])
function member(name,b){
 const fields=[name+'/',String(now),'0','0','100644',String(b.length)]
 const head=fields.map((f,i)=>f.padEnd([16,12,6,6,8,10][i])).join('')+String.fromCharCode(96)+'\n'
 return Buffer.concat([Buffer.from(head),b,Buffer.from(b.length%2?'\n':'')])
}
const deb=Buffer.concat([Buffer.from('!<arch>\n'),member('debian-binary',Buffer.from('2.0\n')),member('control.tar.gz',control),member('data.tar.gz',data)])
fs.writeFileSync(out+'changan735_2.1.0-2_amd64.deb',deb)
console.log('Linux x86-64 ELF validation OK, '+files.length+' entries')

