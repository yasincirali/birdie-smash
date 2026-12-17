import json, sys, glob, os
for f in glob.glob(os.path.join(sys.argv[1], "*.json")):
    d = json.load(open(f)); R = lambda p: (-p[0], p[1], -p[2])
    with open(f[:-5] + ".txt", "w") as o:
        for b in d["kemik"]: o.write("K %s %s %f %f %f %f %f %f\n" % ((b["ad"], b["ata"] or "-") + R(b["bas"]) + R(b["uc"])))
        for g in d["govde"]: o.write("G %s %f %f %f\n" % ((g[0],) + R(g[1:])))
        for r in d["raket"]: o.write("R %f %f %f\n" % R(r))
        o.write("A %f %f %f\n" % R(d["kafa"]))
