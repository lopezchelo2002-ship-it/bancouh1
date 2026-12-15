using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using ExamenUH.Entidades;

namespace ExamenUH.Datos
{
    // Unico lugar donde se abre una conexion. Todo se ejecuta con procedimientos almacenados
    // y parametros (nunca se concatena texto en una consulta).
    internal static class AccesoSql
    {
        private static string CadenaConexion
        {
            get
            {
                ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["ExamenDB"];
                if (cs == null)
                    throw new ErrorDatosException("Falta la cadena de conexion 'ExamenDB' en Web.config.", null);
                return cs.ConnectionString;
            }
        }

        public static SqlParameter P(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        // Traduce los THROW 50001..50999 de los procedimientos a mensajes para el usuario.
        private static Exception Traducir(SqlException ex)
        {
            if (ex.Number >= 50000 && ex.Number <= 50999)
                return new ReglaNegocioException(ex.Message);
            return new ErrorDatosException("Error al acceder a la base de datos.", ex);
        }

        // Ejecuta un procedimiento y convierte cada fila con la funcion 'mapa'.
        public static List<T> Consultar<T>(string procedimiento, Func<SqlDataReader, T> mapa, params SqlParameter[] parametros)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(CadenaConexion))
                using (SqlCommand cmd = Crear(cn, procedimiento, parametros))
                {
                    cn.Open();
                    List<T> lista = new List<T>();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                            lista.Add(mapa(dr));
                    }
                    return lista;
                }
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
        }

        // Para procedimientos que devuelven dos conjuntos de resultados seguidos.
        public static void ConsultarDos(string procedimiento, Action<SqlDataReader> leer, params SqlParameter[] parametros)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(CadenaConexion))
                using (SqlCommand cmd = Crear(cn, procedimiento, parametros))
                {
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        leer(dr);
                    }
                }
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
        }

        // INSERT que devuelve el nuevo ID, o UPDATE/DELETE que devuelve filas afectadas.
        public static int Escalar(string procedimiento, params SqlParameter[] parametros)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(CadenaConexion))
                using (SqlCommand cmd = Crear(cn, procedimiento, parametros))
                {
                    cn.Open();
                    object r = cmd.ExecuteScalar();
                    return (r == null || r == DBNull.Value) ? 0 : Convert.ToInt32(r);
                }
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
        }

        // Procedimientos que no devuelven nada.
        public static void Ejecutar(string procedimiento, params SqlParameter[] parametros)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(CadenaConexion))
                using (SqlCommand cmd = Crear(cn, procedimiento, parametros))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw Traducir(ex);
            }
        }

        private static SqlCommand Crear(SqlConnection cn, string procedimiento, SqlParameter[] parametros)
        {
            SqlCommand cmd = new SqlCommand(procedimiento, cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 30;
            if (parametros != null)
                cmd.Parameters.AddRange(parametros);
            return cmd;
        }
    }
}
