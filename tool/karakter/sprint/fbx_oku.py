import struct, zlib, numpy as np
class N:
    __slots__=('name','props','ch')
    def __init__(s,n,p,c): s.name=n; s.props=p; s.ch=c
    def find(s,n): return [c for c in s.ch if c.name==n]
    def one(s,n):
        r=s.find(n); return r[0] if r else None
def load(path):
    d=open(path,'rb').read()
    assert d[:20]==b'Kaydara FBX Binary  '
    ver=struct.unpack('<I',d[23:27])[0]
    big=ver>=7500
    def rd(o):
        if big: end,np_,pl=struct.unpack('<QQQ',d[o:o+24]); o+=24
        else: end,np_,pl=struct.unpack('<III',d[o:o+12]); o+=12
        if end==0: return None,o
        nl=d[o]; o+=1; name=d[o:o+nl].decode('latin1'); o+=nl
        props=[]
        for _ in range(np_):
            t=chr(d[o]); o+=1
            if t=='Y': props.append(struct.unpack('<h',d[o:o+2])[0]); o+=2
            elif t=='C': props.append(d[o]!=0); o+=1
            elif t=='I': props.append(struct.unpack('<i',d[o:o+4])[0]); o+=4
            elif t=='F': props.append(struct.unpack('<f',d[o:o+4])[0]); o+=4
            elif t=='D': props.append(struct.unpack('<d',d[o:o+8])[0]); o+=8
            elif t=='L': props.append(struct.unpack('<q',d[o:o+8])[0]); o+=8
            elif t in 'fdlib':
                ln,enc,cl=struct.unpack('<III',d[o:o+12]); o+=12; raw=d[o:o+cl]; o+=cl
                if enc==1: raw=zlib.decompress(raw)
                dt={'f':'<f4','d':'<f8','l':'<i8','i':'<i4','b':'u1'}[t]
                props.append(np.frombuffer(raw,dtype=dt))
            elif t in 'SR':
                ln=struct.unpack('<I',d[o:o+4])[0]; o+=4; v=d[o:o+ln]; o+=ln
                props.append(v.decode('latin1') if t=='S' else v)
            else: raise Exception('type '+t)
        ch=[]
        while o<end:
            c,o2=rd(o)
            if c is None: o=o2; break
            ch.append(c); o=o2
        return N(name,props,ch),end
    o=27; top=[]
    while o<len(d):
        n,o=rd(o)
        if n is None: break
        top.append(n)
    return ver,N('root',[],top)
def p70(node):
    r={}
    p=node.one('Properties70')
    if p:
        for c in p.ch: r[c.props[0]]=c.props[4:]
    return r
