using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace ModuloAdicional
{
    public class LicenciaOnline
    {
        private const string API = "https://179.197.87.25:8443/api/validar";
        private const string PIN = "400121437725AC5FEAE3E530EDDA65A892C6AAEAA76809F65DE0BF8475CA1D2E";
        private const string XMLKEY = "<RSAKeyValue><Modulus>ylpnmAqMozXDIv1NlaO0A9hjyTe9lQ3/ujSfawJNN3ND+jaXAfrC1aFJAif4MNEuO8O4iZ6OCQdNvjPQIVkD/3I3O2Bxb6qaJXL+Nb6Hvb7haerVPigE65ZkfpkgFu8drUCtyTdn/bAlYwX9bOTFhAM7yi8xp+JKKWJIZbbXKgrOPr0zqzaOj0AYduJODHM6k2OWLVbg+vKgS6C4eEv/kZSLAMGCAUUzlpt6pxImYqmql3AbHosuPjrzJa/+YEptbyXNiKaP7PzoI86ztjrRc+Df63NeXNMHi8I7YIkJ9MEK0qX+5+JrRxb3JT/yEJI4urCbNtGC4EXnQ8w9eEqy7w==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private static readonly string CacheFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lic_cache.dat");
        private const long GraciaSeg = 72 * 3600;

        public class Resultado
        {
            public bool Activa;
            public bool Online;
            public string Mensaje;
        }

        public static Resultado Validar()
        {
            string nonce = Guid.NewGuid().ToString("N");
            Log("inicio");
            string empresa = (Tools.strCte == null) ? "" : Tools.strCte.Trim();
            string idinst = (Tools.strId == null) ? "" : Tools.strId.Trim();
            int anio = DateTime.Now.Year;
            string mes = MesNombre(DateTime.Now.Month);
            string[] codigos = CodigosLocales();
            if (codigos.Length == 0)
            {
                Log("sin codigos locales");
                return Inactivo("No hay licencia instalada en el programa", false);
            }
            StringBuilder cj = new StringBuilder("[");
            for (int ci = 0; ci < codigos.Length; ci++)
            {
                if (ci > 0) { cj.Append(","); }
                cj.Append("\"").Append(Esc(codigos[ci])).Append("\"");
            }
            cj.Append("]");
            string body = "{\"idinstalacion\":\"" + Esc(idinst) + "\",\"empresa\":\"" + Esc(empresa) +
                          "\",\"codigos\":" + cj.ToString() + ",\"anio\":" + anio + ",\"mes\":\"" + mes + "\",\"nonce\":\"" + nonce + "\"}";

            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(API);
                req.Method = "POST";
                req.ContentType = "application/json";
                req.Timeout = 8000;
                req.ReadWriteTimeout = 8000;
                req.KeepAlive = false;
                req.ServerCertificateValidationCallback = delegate(object s, System.Security.Cryptography.X509Certificates.X509Certificate cert,
                    System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors err)
                {
                    return CertHash(cert) == PIN;
                };

                byte[] data = Encoding.UTF8.GetBytes(body);
                req.ContentLength = data.Length;
                using (Stream st = req.GetRequestStream()) { st.Write(data, 0, data.Length); }

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string json = sr.ReadToEnd();
                    Log("respuesta len=" + json.Length);
                    string payload = GetStr(json, "payload");
                    string firma = GetStr(json, "firma");
                    if (payload.Length == 0 || firma.Length == 0) { return Inactivo("Respuesta invalida", true); }
                    Log("payload=" + payload);
                    if (!Verify(payload, firma)) { Log("firma invalida"); return Inactivo("Firma invalida", true); }
                    if (GetStr(payload, "nonce") != nonce) { return Inactivo("Nonce invalido", true); }
                    long ts = GetLong(payload, "ts");
                    long ahora = NowUnix();
                    if (Math.Abs(ahora - ts) > 300) { return Inactivo("Respuesta vencida", true); }

                    bool activa = GetBool(payload, "activa");
                    Log("activa=" + activa);
                    GuardarCache(payload, firma);
                    Log("cache guardada");
                    return new Resultado { Activa = activa, Online = true, Mensaje = activa ? "Licencia vigente" : "Los codigos instalados no estan vigentes en el panel" };
                }
            }
            catch (Exception ex)
            {
                Log("EX " + ex.GetType().Name + ": " + ex.Message);
                bool activaCache;
                if (LeerCache(out activaCache))
                {
                    return new Resultado { Activa = activaCache, Online = false, Mensaje = activaCache ? "Modo sin conexion (cache)" : "Licencia no vigente (cache)" };
                }
                return new Resultado { Activa = false, Online = false, Mensaje = "Sin conexion y sin licencia en cache" };
            }
        }

        private static void Log(string s)
        {
            try { File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lic_debug.log"), DateTime.Now.ToString("HH:mm:ss") + " " + s + "\r\n"); } catch { }
        }

        private static string[] CodigosLocales()
        {
            System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
            try
            {
                SqlQuery_Conn q = new SqlQuery_Conn();
                System.Data.SqlClient.SqlDataReader r = (System.Data.SqlClient.SqlDataReader)q.execReader_conn("select a from G");
                while (r.Read())
                {
                    string s = (r[0] == null) ? "" : r[0].ToString().Trim();
                    if (s.Length > 0 && !list.Contains(s)) { list.Add(s); }
                }
                r.Close();
            }
            catch (Exception ex) { Log("G " + ex.Message); }
            return list.ToArray();
        }
        public static bool MesActivo(int anio, int mes)
        {
            // TRIAL INTERINO: mientras el hub de licencias no está en producción,
            // las operaciones se permiten mientras el periodo de prueba esté
            // vigente, sin consultar el hub. Al activar el hub: Trial.Activo = false.
            if (Trial.Activo) { return Trial.Vigente(); }
            string tag = anio.ToString("0000") + "-" + mes.ToString("00");
            string nonce = Guid.NewGuid().ToString("N");
            string empresa = (Tools.strCte == null) ? "" : Tools.strCte.Trim();
            string idinst = (Tools.strId == null) ? "" : Tools.strId.Trim();
            string body = "{\"idinstalacion\":\"" + Esc(idinst) + "\",\"empresa\":\"" + Esc(empresa) +
                          "\",\"codigos\":[],\"meses\":[\"" + tag + "\"],\"anio\":" + anio + ",\"mes\":\"\",\"nonce\":\"" + nonce + "\"}";
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(API);
                req.Method = "POST";
                req.ContentType = "application/json";
                req.Timeout = 8000;
                req.ReadWriteTimeout = 8000;
                req.KeepAlive = false;
                req.ServerCertificateValidationCallback = delegate(object s, System.Security.Cryptography.X509Certificates.X509Certificate cert,
                    System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors err)
                {
                    return CertHash(cert) == PIN;
                };
                byte[] data = Encoding.UTF8.GetBytes(body);
                req.ContentLength = data.Length;
                using (Stream st = req.GetRequestStream()) { st.Write(data, 0, data.Length); }
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string json = sr.ReadToEnd();
                    string payload = GetStr(json, "payload");
                    string firma = GetStr(json, "firma");
                    if (payload.Length == 0 || firma.Length == 0) { return false; }
                    if (!Verify(payload, firma)) { Log("mes firma invalida"); return false; }
                    if (GetStr(payload, "nonce") != nonce) { Log("mes nonce invalido"); return false; }
                    long ts = GetLong(payload, "ts");
                    if (Math.Abs(NowUnix() - ts) > 300) { Log("mes ts vencido"); return false; }
                    return GetBool(payload, "activa");
                }
            }
            catch (Exception ex) { Log("mes EX " + ex.Message); return false; }
        }
        private static Resultado Inactivo(string m, bool online)
        {
            return new Resultado { Activa = false, Online = online, Mensaje = m };
        }

        private static string CertHash(System.Security.Cryptography.X509Certificates.X509Certificate cert)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] h = sha.ComputeHash(cert.GetRawCertData());
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < h.Length; i++) { sb.Append(h[i].ToString("X2")); }
                return sb.ToString();
            }
        }

        private static bool Verify(string payload, string firmaB64)
        {
            try
            {
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
                {
                    rsa.FromXmlString(XMLKEY);
                    return rsa.VerifyData(Encoding.UTF8.GetBytes(payload), "SHA256", Convert.FromBase64String(firmaB64));
                }
            }
            catch { return false; }
        }

        private static void GuardarCache(string payload, string firma)
        {
            try
            {
                File.WriteAllText(CacheFile, NowUnix().ToString(CultureInfo.InvariantCulture) + "\n" + payload + "\n" + firma, Encoding.UTF8);
            }
            catch { }
        }

        private static bool LeerCache(out bool activa)
        {
            activa = false;
            try
            {
                if (!File.Exists(CacheFile)) { return false; }
                string[] l = File.ReadAllLines(CacheFile, Encoding.UTF8);
                if (l.Length < 3) { return false; }
                long ts = long.Parse(l[0], CultureInfo.InvariantCulture);
                if (Math.Abs(NowUnix() - ts) > GraciaSeg) { return false; }
                if (!Verify(l[1], l[2])) { return false; }
                activa = GetBool(l[1], "activa");
                return true;
            }
            catch { return false; }
        }

        private static long NowUnix() { return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds; }

        public static string MesNombre(int m)
        {
            string[] n = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };
            return n[m - 1];
        }

        private static string Esc(string s)
        {
            if (s == null) { return ""; }
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string GetStr(string json, string key)
        {
            string pat = "\"" + key + "\":\"";
            int i = json.IndexOf(pat, StringComparison.Ordinal);
            if (i < 0) { return ""; }
            i += pat.Length;
            StringBuilder sb = new StringBuilder();
            for (int j = i; j < json.Length; j++)
            {
                char c = json[j];
                if (c == '\\' && j + 1 < json.Length)
                {
                    char nx = json[j + 1];
                    if (nx == '"' || nx == '\\') { sb.Append(nx); j++; }
                    else if (nx == 'n') { sb.Append('\n'); j++; }
                    else { sb.Append(c); }
                    continue;
                }
                if (c == '"') { break; }
                sb.Append(c);
            }
            return sb.ToString();
        }

        private static bool GetBool(string json, string key)
        {
            string pat = "\"" + key + "\":";
            int i = json.IndexOf(pat, StringComparison.Ordinal);
            if (i < 0) { return false; }
            i += pat.Length;
            return json.Substring(i).StartsWith("true", StringComparison.OrdinalIgnoreCase);
        }

        private static long GetLong(string json, string key)
        {
            string pat = "\"" + key + "\":";
            int i = json.IndexOf(pat, StringComparison.Ordinal);
            if (i < 0) { return 0; }
            i += pat.Length;
            int j = i;
            while (j < json.Length && (char.IsDigit(json[j]) || json[j] == '-')) { j++; }
            long v;
            if (long.TryParse(json.Substring(i, j - i), NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) { return v; }
            return 0;
        }
    }
}
