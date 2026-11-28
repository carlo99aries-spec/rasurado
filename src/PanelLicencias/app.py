import os, time, base64, hashlib, hmac, secrets, datetime, json
from functools import wraps
from flask import Flask, request, session, redirect, url_for, render_template_string, flash
import pymysql
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes
from cryptography.hazmat.primitives import padding

app = Flask(__name__)
app.secret_key = os.getenv("SECRET_KEY", secrets.token_hex(32))

DB = dict(
    host=os.environ.get("DB_HOST", "127.0.0.1"),
    user=os.environ.get("DB_USER", "modlic_app"),
    password=os.getenv("DB_PASS", ""),
    database=os.environ.get("DB_NAME", "modlic_priv"),
    charset="utf8mb4",
    cursorclass=pymysql.cursors.DictCursor,
)

app.config.update(
    SESSION_COOKIE_HTTPONLY=True,
    SESSION_COOKIE_SECURE=True,
    SESSION_COOKIE_SAMESITE="Lax",
)

@app.after_request
def _headers(r):
    r.headers["X-Frame-Options"] = "DENY"
    r.headers["X-Content-Type-Options"] = "nosniff"
    r.headers["Referrer-Policy"] = "no-referrer"
    r.headers["Content-Security-Policy"] = "default-src 'self'; style-src 'self' 'unsafe-inline'; script-src 'self' 'unsafe-inline'"
    return r

FAILS = {}
MAX_FAILS = 5
LOCK_MIN = 15

def _bloqueado(ip):
    rec = FAILS.get(ip)
    if not rec:
        return False
    cnt, ts = rec
    if time.time() - ts > LOCK_MIN * 60:
        FAILS.pop(ip, None)
        return False
    return cnt >= MAX_FAILS

def _fallo(ip):
    cnt, ts = FAILS.get(ip, (0, time.time()))
    FAILS[ip] = (cnt + 1, time.time())

def pass_policy(u, p):
    errs = []
    if len(p) < 12: errs.append("Minimo 12 caracteres")
    if not any(c.isupper() for c in p): errs.append("Falta una mayuscula")
    if not any(c.islower() for c in p): errs.append("Falta una minuscula")
    if not any(c.isdigit() for c in p): errs.append("Falta un numero")
    if not any(not c.isalnum() for c in p): errs.append("Falta un simbolo")
    if u and u.lower() in p.lower(): errs.append("No puede contener el usuario")
    if len(set(p)) < 5: errs.append("Demasiados caracteres repetidos")
    comunes = ("123456","12345678","password","admin","qwerty","abc123","iloveyou","bienvenido","mantenimiento","contraseña","contrasena")
    if p.lower() in comunes: errs.append("Contrasena demasiado comun")
    return errs

MYKEY = "La Puta MADRE CONH E LCOSIGSFSFGSD"
SALT_PREFIX = "vault-core-9174 ops key"
MESES = ["Enero","Febrero","Marzo","Abril","Mayo","Junio","Julio","Agosto","Septiembre","Octubre","Noviembre","Diciembre"]

def db():
    return pymysql.connect(**DB)

def q(sql, args=(), one=False):
    con = db()
    try:
        with con.cursor() as cur:
            cur.execute(sql, args)
            rows = cur.fetchall()
            con.commit()
            return (rows[0] if rows else None) if one else rows
    finally:
        con.close()

def ex(sql, args=()):
    con = db()
    try:
        with con.cursor() as cur:
            cur.execute(sql, args)
            con.commit()
            return cur.lastrowid
    finally:
        con.close()

def enc3(texto):
    key = hashlib.md5(MYKEY.encode("utf-16-le")).digest()
    padder = padding.PKCS7(64).padder()
    data = padder.update(texto.encode("ascii")) + padder.finalize()
    cipher = Cipher(algorithms.TripleDES(key), modes.ECB())
    enc = cipher.encryptor()
    return base64.b64encode(enc.update(data) + enc.finalize()).decode()

def lic_encrypt(plain, secret):
    salt = (SALT_PREFIX + secret).encode("utf-16-le")
    dk = hashlib.pbkdf2_hmac("sha1", secret.encode("utf-8"), salt, 1000, 48)
    iv, key = dk[:16], dk[16:48]
    padder = padding.PKCS7(128).padder()
    data = padder.update(plain.encode("utf-16-le")) + padder.finalize()
    cipher = Cipher(algorithms.AES(key), modes.CBC(iv))
    enc = cipher.encryptor()
    return base64.b64encode(enc.update(data) + enc.finalize()).decode()

def generar(c, anio, meses):
    secret = c["empresa"] + c["servidor"] + c["idInstalacion"]
    out = []
    for mes in meses:
        plain = "%s;##;%s;###;%s;####;1" % (c["empresa"], anio, mes)
        out.append((mes, lic_encrypt(plain, secret)))
    return out

def hash_pass(passw, salt=None):
    salt = salt or secrets.token_hex(16)
    return hashlib.pbkdf2_hmac("sha256", passw.encode(), bytes.fromhex(salt), 200000).hex(), salt

def check_login(u, p):
    row = q("SELECT * FROM UsuariosWeb WHERE usuario=%s", (u,), one=True)
    if not row:
        return False
    h, _ = hash_pass(p, row["salt"])
    return hmac.compare_digest(h, row["pass_hash"])

def login_required(f):
    @wraps(f)
    def wrap(*a, **k):
        if not session.get("user"):
            return redirect(url_for("login"))
        return f(*a, **k)
    return wrap

def csrf_token():
    if "csrf" not in session:
        session["csrf"] = secrets.token_hex(16)
    return session["csrf"]

def csrf_ok():
    return session.get("csrf") and request.form.get("csrf") == session.get("csrf")

BASE = """
<!doctype html><html lang="es"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>Licencias</title>
<style>
:root{--bg:#0f1020;--card:#171a2e;--line:#262a45;--tx:#e8e9f3;--mut:#9aa0bd;--acc:#7c5cff;--ok:#22c55e;--bad:#ef4444}
*{box-sizing:border-box}body{margin:0;font-family:system-ui,-apple-system,Segoe UI,Roboto,sans-serif;background:var(--bg);color:var(--tx)}
a{color:var(--acc);text-decoration:none}
.top{display:flex;align-items:center;gap:16px;padding:14px 22px;border-bottom:1px solid var(--line);background:#121426;position:sticky;top:0}
.brand{font-weight:700}.brand span{color:var(--acc)}
.wrap{max-width:1100px;margin:26px auto;padding:0 18px}
.card{background:var(--card);border:1px solid var(--line);border-radius:14px;padding:18px;margin-bottom:18px}
h1{font-size:22px;margin:0 0 14px}h2{font-size:15px;margin:0 0 12px;color:var(--mut);text-transform:uppercase;letter-spacing:.08em}
table{width:100%;border-collapse:collapse}th,td{padding:10px 8px;border-bottom:1px solid var(--line);text-align:left;font-size:14px}
th{color:var(--mut);font-weight:600;font-size:12px;text-transform:uppercase}
tr:hover td{background:#1b1f36}
input,select,textarea{width:100%;padding:10px;border-radius:9px;border:1px solid var(--line);background:#0e1020;color:var(--tx);font-size:14px}
label{display:block;font-size:12px;color:var(--mut);margin:10px 0 5px;text-transform:uppercase;letter-spacing:.06em}
.btn{display:inline-block;padding:10px 14px;border-radius:9px;border:0;background:var(--acc);color:#fff;font-weight:600;cursor:pointer;font-size:14px}
.btn.sec{background:#252a45}.btn.small{padding:6px 10px;font-size:13px}
.row{display:flex;gap:12px;flex-wrap:wrap}.row>div{flex:1;min-width:220px}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:10px}
.mes{border:1px solid var(--line);border-radius:10px;padding:12px;text-align:center;background:#12142a}
.mes.on{border-color:var(--ok);background:#12251a}
.mes b{display:block;margin-bottom:6px}
.pill{display:inline-block;padding:3px 9px;border-radius:999px;font-size:12px;font-weight:600}
.pill.ok{background:#12301f;color:#6ee7a0}.pill.off{background:#2a1520;color:#f0a0b0}
.mut{color:var(--mut);font-size:13px}.flash{background:#1e2a44;border:1px solid #33507e;padding:10px 12px;border-radius:9px;margin-bottom:14px}
pre{background:#0b0d18;border:1px solid var(--line);padding:12px;border-radius:10px;overflow:auto;font-size:12px}
.login{max-width:380px;margin:9vh auto}
</style></head><body>
{% if session.get('user') %}
<div class="top"><div class="brand">Licencias <span>?? MantenimientoV</span></div><div style="flex:1"></div>
<a href="{{ url_for('dashboard') }}">Panel</a> <a href="{{ url_for('emisiones') }}">Bitacora</a>
<a href="{{ url_for('cuenta') }}">Cuenta</a> <a href="{{ url_for('logout') }}" class="mut">Salir ({{ session.get('user') }})</a></div>
{% endif %}
<div class="wrap">
{% with msgs = get_flashed_messages() %}{% for m in msgs %}<div class="flash">{{ m }}</div>{% endfor %}{% endwith %}
{{ body|safe }}
</div></body></html>
"""

def page(body):
    return render_template_string(BASE, body=body)

@app.route("/login", methods=["GET","POST"])
def login():
    if request.method == "POST":
        ip = request.remote_addr or "?"
        if _bloqueado(ip):
            return page('<div class="card login"><h1>Acceso</h1><div class="flash">Demasiados intentos. Espera 15 minutos.</div>' + form_login() + '</div>')
        if check_login(request.form.get("u",""), request.form.get("p","")):
            FAILS.pop(ip, None)
            session["user"] = request.form.get("u")
            session["csrf"] = secrets.token_hex(16)
            return redirect(url_for("dashboard"))
        _fallo(ip)
        return page('<div class="card login"><h1>Acceso</h1><div class="flash">Credenciales incorrectas</div>' + form_login() + '</div>')
    return page('<div class="card login"><h1>Acceso</h1>' + form_login() + '</div>')

def form_login():
    return """<form method="post"><label>Usuario</label><input name="u" autofocus>
<label>Contrase??a</label><input name="p" type="password">
<div style="margin-top:16px"><button class="btn">Entrar</button></div></form>"""

@app.route("/logout")
def logout():
    session.clear()
    return redirect(url_for("login"))

@app.route("/")
@login_required
def dashboard():
    clientes = q("SELECT * FROM Clientes ORDER BY nombre")
    emi = q("SELECT COUNT(*) c FROM Emisiones", one=True)
    act = q("SELECT COUNT(*) c FROM Clientes WHERE activo=1", one=True)
    rows = ""
    for c in clientes or []:
        rows += ("<tr><td><a href='%s'>%s</a><div class='mut'>%s</div></td><td class='mut'>%s</td>"
                 "<td>%s</td><td><a class='btn small sec' href='%s'>Gestionar</a></td></tr>") % (
                 url_for('cliente', cid=c['id']), c['nombre'], c['empresa'], c['servidor'],
                 '<span class="pill ok">Activo</span>' if c['activo'] else '<span class="pill off">Inactivo</span>',
                 url_for('cliente', cid=c['id']))
    body = """
    <div class="card"><h1>Panel de licencias</h1><div class="row">
    <div class="card" style="margin:0"><h2>Clientes</h2><div style="font-size:26px">%s</div></div>
    <div class="card" style="margin:0"><h2>Activos</h2><div style="font-size:26px">%s</div></div>
    <div class="card" style="margin:0"><h2>Licencias emitidas</h2><div style="font-size:26px">%s</div></div></div></div>
    <div class="card"><h2>Clientes</h2><div style="margin-bottom:12px"><a class="btn" href="%s">+ Nuevo cliente</a></div>
    <table><thead><tr><th>Cliente</th><th>Servidor</th><th>Estado</th><th></th></tr></thead><tbody>%s</tbody></table></div>
    """ % (len(clientes or []), act['c'] if act else 0, emi['c'] if emi else 0, url_for('cliente_nuevo'),
           rows or '<tr><td colspan="4" class="mut">Aun no hay clientes</td></tr>')
    return page(body)

@app.route("/clientes/nuevo", methods=["GET","POST"])
@login_required
def cliente_nuevo():
    if request.method == "POST":
        if not csrf_ok(): return page('<div class="card">CSRF invalido</div>')
        ex("INSERT INTO Clientes (nombre,empresa,servidor,idInstalacion,contacto,telefono,notas) VALUES (%s,%s,%s,%s,%s,%s,%s)",
           (request.form["nombre"], request.form["empresa"], request.form["servidor"], request.form["idInstalacion"],
            request.form.get("contacto",""), request.form.get("telefono",""), request.form.get("notas","")))
        flash("Cliente creado")
        return redirect(url_for("dashboard"))
    return page('<div class="card"><h1>Nuevo cliente</h1>' + form_cliente(None) + '</div>')

def form_cliente(c):
    v = lambda k: (c[k] if c and c.get(k) is not None else "")
    return """<form method="post"><input type="hidden" name="csrf" value="%s">
<div class="row"><div><label>Nombre comercial</label><input name="nombre" value="%s" required></div>
<div><label>Empresa (SoftRestaurant)</label><input name="empresa" value="%s" required></div></div>
<div class="row"><div><label>Servidor</label><input name="servidor" value="%s" required></div>
<div><label>Id instalacion</label><input name="idInstalacion" value="%s" required></div></div>
<div class="row"><div><label>Contacto</label><input name="contacto" value="%s"></div>
<div><label>Telefono</label><input name="telefono" value="%s"></div></div>
<label>Notas</label><textarea name="notas" rows="2">%s</textarea>
<div style="margin-top:16px"><button class="btn">Guardar</button></div></form>""" % (
    csrf_token(), v('nombre'), v('empresa'), v('servidor'), v('idInstalacion') or '1', v('contacto'), v('telefono'), v('notas'))

@app.route("/clientes/<int:cid>")
@login_required
def cliente(cid):
    c = q("SELECT * FROM Clientes WHERE id=%s", (cid,), one=True)
    if not c: return page('<div class="card">Cliente no existe</div>')
    anio = int(request.args.get("anio", datetime.date.today().year))
    ems = q("SELECT mes FROM Emisiones WHERE cliente=%s AND anio=%s", (c["nombre"], anio))
    hechos = {e["mes"] for e in ems or []}
    celdas = ""
    for m in MESES:
        on = m in hechos
        celdas += '<label class="mes %s"><b>%s</b><input type="checkbox" name="meses" value="%s" %s><span class="mut">%s</span></label>' % (
            "on" if on else "", m, m, "checked" if on else "", "Emitida" if on else "Pendiente")
    anios = "".join('<option value="%d" %s>%d</option>' % (y, "selected" if y == anio else "", y) for y in range(anio-1, anio+3))
    body = """
    <div class="card"><h1>%s</h1><div class="mut">Empresa: %s ?? Servidor: %s ?? Id: %s</div>
    <div style="margin-top:10px"><a class="btn small sec" href="%s">Editar</a></div></div>
    <div class="card"><h2>Licencias %d</h2>
    <form method="get" style="margin-bottom:12px"><select name="anio" onchange="this.form.submit()" style="max-width:140px">%s</select></form>
    <form method="post" action="%s"><input type="hidden" name="csrf" value="%s"><input type="hidden" name="anio" value="%d">
    <div class="grid">%s</div><div class="mut" style="margin-top:10px">Desmarca un mes y guarda para revocarlo. Desmarcar todos y guardar revoca el anio completo.</div><div style="margin-top:16px"><button class="btn">Guardar cambios (generar / revocar)</button></div></form></div>
    """ % (c['nombre'], c['empresa'], c['servidor'], c['idInstalacion'], url_for('cliente_editar', cid=cid),
           anio, anios, url_for('emitir', cid=cid), csrf_token(), anio, celdas)
    body += """
    <div class="card"><h2>Zona de riesgo</h2>
    <div class="mut">Desmarcar un mes elimina su registro de licencia del panel (no borra nada en el equipo del cliente).</div>
    <form method="post" action="%s" onsubmit="return confirm('Eliminar el cliente y todos sus registros de licencia?');" style="margin-top:12px">
      <input type="hidden" name="csrf" value="%s">
      <button class="btn" style="background:#b42318">Eliminar cliente</button>
    </form></div>
    """ % (url_for('cliente_eliminar', cid=cid), csrf_token())
    return page(body)

@app.route("/clientes/<int:cid>/editar", methods=["GET","POST"])
@login_required
def cliente_editar(cid):
    c = q("SELECT * FROM Clientes WHERE id=%s", (cid,), one=True)
    if not c: return page('<div class="card">Cliente no existe</div>')
    if request.method == "POST":
        if not csrf_ok(): return page('<div class="card">CSRF invalido</div>')
        ex("UPDATE Clientes SET nombre=%s,empresa=%s,servidor=%s,idInstalacion=%s,contacto=%s,telefono=%s,notas=%s,activo=%s WHERE id=%s",
           (request.form["nombre"], request.form["empresa"], request.form["servidor"], request.form["idInstalacion"],
            request.form.get("contacto",""), request.form.get("telefono",""), request.form.get("notas",""),
            1 if request.form.get("activo") else 0, cid))
        flash("Cliente actualizado")
        return redirect(url_for("cliente", cid=cid))
    extra = '<label style="margin-top:12px"><input type="checkbox" name="activo" %s style="width:auto"> Activo</label>' % ("checked" if c["activo"] else "")
    return page('<div class="card"><h1>Editar %s</h1>%s%s</div>' % (c["nombre"], form_cliente(c), extra))

@app.route("/clientes/<int:cid>/emitir", methods=["POST"])
@login_required
def emitir(cid):
    if not csrf_ok(): return page('<div class="card">CSRF invalido</div>')
    c = q("SELECT * FROM Clientes WHERE id=%s", (cid,), one=True)
    if not c: return page('<div class="card">Cliente no existe</div>')
    anio = int(request.form.get("anio", datetime.date.today().year))
    meses = request.form.getlist("meses")
    seleccion = set(meses)
    actuales = q("SELECT mes FROM Emisiones WHERE cliente=%s AND anio=%s", (c["nombre"], anio)) or []
    if not meses and not actuales:
        flash("Selecciona al menos un mes")
        return redirect(url_for("cliente", cid=cid, anio=anio))

    # revocar los meses que ya no estan marcados
    revocados = 0
    for row in actuales:
        if row["mes"] not in seleccion:
            ex("DELETE FROM Emisiones WHERE cliente=%s AND anio=%s AND mes=%s", (c["nombre"], anio, row["mes"]))
            revocados += 1

    # generar/renovar los marcados
    pares = generar(c, anio, meses) if meses else []
    for mes, blob in pares:
        ex("DELETE FROM Emisiones WHERE cliente=%s AND anio=%s AND mes=%s", (c["nombre"], anio, mes))
        ex("INSERT INTO Emisiones (cliente,empresa,servidor,idInstalacion,anio,mes,licencia,operador,notas) VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s)",
           (c["nombre"], c["empresa"], c["servidor"], c["idInstalacion"], anio, mes, blob, session.get("user"), "panel web"))

    if pares or revocados:
        flash("Generados/renovados: %d · Revocados: %d" % (len(pares), revocados))
    texto = "\n".join(b for _, b in pares)
    body = """
    <div class="card"><h1>Licencias emitidas</h1><div class="mut">%s ?? %d ?? %d mes(es)</div>
    <p class="mut">Copia y pega en el modulo (Licencias ??? Agregar) o usa el script en la maquina del cliente.</p>
    <pre id="lic">%s</pre>
    <button class="btn sec" onclick="copiarLic()">Copiar</button>
    <script>
function copiarLic(){
  var t=document.getElementById('lic').innerText;
  function fb(){
    var a=document.createElement('textarea');
    a.value=t; a.style.position='fixed'; a.style.left='-9999px';
    document.body.appendChild(a); a.focus(); a.select();
    var ok=false;
    try{ ok=document.execCommand('copy'); }catch(e){}
    document.body.removeChild(a);
    alert(ok?'Copiado':'No se pudo copiar: selecciona el texto y usa Ctrl+C');
  }
  if(navigator.clipboard && window.isSecureContext){
    navigator.clipboard.writeText(t).then(function(){alert('Copiado');}).catch(fb);
  } else { fb(); }
}
</script>
    <a class="btn" href="%s">Volver</a></div>
    """ % (c['nombre'], anio, len(pares), texto, url_for('cliente', cid=cid, anio=anio))
    return page(body)


@app.route("/clientes/<int:cid>/eliminar", methods=["POST"])
@login_required
def cliente_eliminar(cid):
    if not csrf_ok():
        return page('<div class="card">CSRF invalido</div>')
    c = q("SELECT * FROM Clientes WHERE id=%s", (cid,), one=True)
    if c:
        ex("DELETE FROM Emisiones WHERE cliente=%s", (c["nombre"],))
        ex("DELETE FROM Clientes WHERE id=%s", (cid,))
        flash("Cliente eliminado y licencias liberadas")
    return redirect(url_for("dashboard"))

@app.route("/emisiones")
@login_required
def emisiones():
    rows = q("SELECT * FROM Emisiones ORDER BY id DESC LIMIT 300")
    tr = ""
    for e in rows or []:
        tr += "<tr><td>%s</td><td>%s</td><td>%s</td><td>%s</td><td class='mut'>%s</td></tr>" % (
            e['fecha'], e['cliente'], e['anio'], e['mes'], e['operador'] or '')
    body = """<div class="card"><h1>Bitacora de emisiones</h1>
    <table><thead><tr><th>Fecha</th><th>Cliente</th><th>Anio</th><th>Mes</th><th>Operador</th></tr></thead>
    <tbody>%s</tbody></table></div>""" % (tr or '<tr><td colspan="5" class="mut">Sin registros</td></tr>')
    return page(body)


@app.route("/cuenta", methods=["GET", "POST"])
@login_required
def cuenta():
    u = session.get("user")
    if request.method == "POST":
        if not csrf_ok():
            return page('<div class="card">CSRF invalido</div>')
        actual = request.form.get("actual", "")
        nuevo = request.form.get("nuevo", "")
        conf = request.form.get("conf", "")
        nuevo_u = (request.form.get("usuario", "") or u).strip()
        if not check_login(u, actual):
            flash("La contrasena actual no es correcta")
        elif nuevo != conf:
            flash("La confirmacion no coincide")
        else:
            errs = pass_policy(nuevo_u, nuevo)
            if errs:
                flash(" | ".join(errs))
            else:
                h, salt = hash_pass(nuevo)
                ex("UPDATE UsuariosWeb SET usuario=%s, pass_hash=%s, salt=%s WHERE usuario=%s", (nuevo_u, h, salt, u))
                session.clear()
                flash("Datos actualizados. Inicia sesion de nuevo.")
                return redirect(url_for("login"))
    body = """
    <div class="card"><h1>Mi cuenta</h1>
    <div class="mut">Usuario actual: <b>%s</b></div>
    <form method="post" style="margin-top:14px"><input type="hidden" name="csrf" value="%s">
    <div class="row"><div><label>Usuario</label><input name="usuario" value="%s" autocomplete="username"></div></div>
    <div class="row"><div><label>Contrasena actual</label><input type="password" name="actual" autocomplete="current-password" required></div></div>
    <div class="row"><div><label>Nueva contrasena</label><input type="password" name="nuevo" autocomplete="new-password" required></div>
    <div><label>Confirmar nueva</label><input type="password" name="conf" autocomplete="new-password" required></div></div>
    <div class="mut" style="margin-top:10px">Minimo 12 caracteres con mayuscula, minuscula, numero y simbolo. No puede contener el usuario.</div>
    <div style="margin-top:16px"><button class="btn">Guardar cambios</button></div></form></div>
    """ % (u, csrf_token(), u)
    return page(body)



# ================= API de validacion online =================
from cryptography.hazmat.primitives import serialization as _ser, hashes as _hashes
from cryptography.hazmat.primitives.asymmetric import padding as _padding

_LIC_PRIV = None
try:
    with open("/opt/licencias/lic_private.pem", "rb") as _f:
        _LIC_PRIV = _ser.load_pem_private_key(_f.read(), password=None)
except Exception:
    _LIC_PRIV = None

_API_FAILS = {}

def _api_bloqueado(ip):
    rec = _API_FAILS.get(ip)
    if not rec:
        return False
    cnt, ts = rec
    if time.time() - ts > 60:
        _API_FAILS.pop(ip, None)
        return False
    return cnt >= 30

def _api_fallo(ip):
    cnt, ts = _API_FAILS.get(ip, (0, time.time()))
    _API_FAILS[ip] = (cnt + 1, time.time())

@app.route("/api/validar", methods=["POST"])
def api_validar():
    ip = request.headers.get("X-Forwarded-For", request.remote_addr or "")
    if _api_bloqueado(ip):
        return {"ok": False, "error": "rate_limit"}, 429
    _api_fallo(ip)
    data = request.get_json(silent=True) or {}
    idinst = str(data.get("idinstalacion") or "").strip()[:64]
    empresa = str(data.get("empresa") or "").strip()[:80]
    nonce = str(data.get("nonce") or "").strip()[:64]
    anio = int(data.get("anio") or datetime.date.today().year)
    mes = str(data.get("mes") or "").strip()[:20]
    codigos = data.get("codigos") or []
    if isinstance(codigos, str):
        codigos = [codigos]
    codigos = [str(x).strip() for x in codigos if str(x).strip()][:20]
    meses_req = data.get("meses") or []
    if isinstance(meses_req, str):
        meses_req = [meses_req]
    meses_req = [str(x).strip()[:7] for x in meses_req if str(x).strip()][:24]
    if not nonce or not (idinst or empresa):
        return {"ok": False, "error": "datos_incompletos"}, 400

    c = q("SELECT * FROM Clientes WHERE idInstalacion=%s", (idinst,), one=True)
    if not c and empresa:
        c = q("SELECT * FROM Clientes WHERE nombre=%s OR empresa=%s LIMIT 1", (empresa, empresa), one=True)

    activo_cliente = bool(c and int(c.get("activo") or 0) == 1)
    codigos_activos = []
    meses_activos = []
    if c:
        for code in codigos:
            rows = q("SELECT anio, mes FROM Emisiones WHERE cliente=%s AND licencia=%s", (c["nombre"], code)) or []
            for row in rows:
                if code not in codigos_activos:
                    codigos_activos.append(code)
                try:
                    mm = MESES.index(row["mes"]) + 1
                    tag = "%04d-%02d" % (int(row["anio"]), mm)
                except Exception:
                    continue
                if tag not in meses_activos:
                    meses_activos.append(tag)

    meses_ok = {}
    if c:
        for m2 in meses_req:
            try:
                yy, mm = m2.split("-")
                mes_nombre = MESES[int(mm) - 1]
                e2 = q("SELECT 1 AS x FROM Emisiones WHERE cliente=%s AND anio=%s AND mes=%s", (c["nombre"], int(yy), mes_nombre), one=True)
                meses_ok[m2] = bool(e2)
            except Exception:
                meses_ok[m2] = False
    else:
        for m2 in meses_req:
            meses_ok[m2] = False
    if meses_req:
        activa = bool(activo_cliente and meses_ok and all(meses_ok.values()))
    else:
        activa = bool(activo_cliente and codigos_activos)

    emitida = False
    if c:
        e = q("SELECT 1 AS x FROM Emisiones WHERE cliente=%s AND anio=%s AND mes=%s", (c["nombre"], anio, mes), one=True)
        emitida = bool(e)

    payload = {
        "activa": activa,
        "cliente": c["nombre"] if c else "",
        "empresa": c["empresa"] if c else "",
        "idinstalacion": (c["idInstalacion"] if c else idinst),
        "anio": anio,
        "mes": mes,
        "emitida": emitida,
        "codigos_recibidos": len(codigos),
        "codigos_activos": len(codigos_activos),
        "meses_activos": meses_activos,
        "meses_ok": meses_ok,
        "nonce": nonce,
        "ts": int(time.time()),
        "version": 2,
    }
    raw = json.dumps(payload, separators=(",", ":"), sort_keys=True).encode()
    firma = ""
    if _LIC_PRIV is not None:
        firma = base64.b64encode(_LIC_PRIV.sign(raw, _padding.PKCS1v15(), _hashes.SHA256())).decode()
    return {"payload": raw.decode(), "firma": firma}

if __name__ == "__main__":
    app.run(host="127.0.0.1", port=8443)

