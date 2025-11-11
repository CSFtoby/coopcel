using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;

namespace Pry_CoopCellModel
{
    public class DataAccess
    {
        string cadenaConexionOracle = null;
        //string gusuario = null;
        //string gpassword = null;
        //string gtnsnames = null;

        public DataAccess(string p_usuario, string p_password, string p_tnsnames)
        {
            string gusuario = p_usuario;
            string gpassword = p_password;
            string gtnsnames = p_tnsnames;
            cadenaConexionOracle = "DATA SOURCE=" + gtnsnames + ";PERSIST SECURITY INFO=True;USER ID=" + gusuario + "; PASSWORD=" + gpassword;
        }

        public DataTable CCL_Obtener_MSM_x_enviar()
        {
            DataTable vl_resultado = new DataTable();
            vl_resultado.Columns.Add("secuencia", typeof(Int32));
            vl_resultado.Columns.Add("fecha");
            vl_resultado.Columns.Add("Origen");
            vl_resultado.Columns.Add("numero_cel");
            vl_resultado.Columns.Add("texto_mensaje");

            OracleDataReader dr;
            OracleCommand cmd = new OracleCommand();

            try
            {
                using (OracleConnection ConexionOracle = new OracleConnection(cadenaConexionOracle))
                {
                    string sql = @"select secuencia,fecha,origen,numero_cel,texto_mensaje
                                     from ccl_cola_mensajes
                                    Where expirado_b = 'N' 
                                      and enviado_b = 'N'";

                    cmd.CommandText = sql;
                    cmd.Connection = ConexionOracle;
                    cmd.CommandType = CommandType.Text;
                    ConexionOracle.Open();
                    dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        while (dr.Read())
                        {
                          vl_resultado.Rows.Add(dr["secuencia"].ToString(),
                                                dr["fecha"].ToString(),
                                                dr["origen"].ToString(),
                                                dr["numero_cel"].ToString(),
                                                dr["texto_mensaje"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en " + ex.TargetSite + " : " + ex.Message);
            }

            return vl_resultado;
        }

        public void CCL_Actualizar_trans_como_enviada(Int32 p_secuencia)
        {
            OracleCommand cmd = new OracleCommand();

            try
            {
                using (OracleConnection ConexionOracle = new OracleConnection(cadenaConexionOracle))
                {
                    string sql = @"UPDATE ccl_cola_mensajes 
                                      set enviado_b = 'S' 
                                    where secuencia = " + p_secuencia.ToString();

                    cmd.CommandText = sql;
                    cmd.Connection = ConexionOracle;
                    cmd.CommandType = CommandType.Text;
                    ConexionOracle.Open();
                    cmd.ExecuteNonQuery();                    
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en " + ex.TargetSite + " : " + ex.Message);
            }
        }

        public void CCL_Actualizar_trans_como_expirada(Int32 p_secuencia)
        {
            OracleCommand cmd = new OracleCommand();
            try
            {
                using (OracleConnection ConexionOracle = new OracleConnection(cadenaConexionOracle))
                {
                    string sql = @"UPDATE ccl_cola_mensajes 
                                      set expirada_b = 'S'
                                    where secuencia = " + p_secuencia.ToString();

                    cmd.CommandText = sql;
                    cmd.Connection = ConexionOracle;
                    cmd.CommandType = CommandType.Text;
                    ConexionOracle.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en " + ex.TargetSite + " : " + ex.Message);
            }
        }

        public void CCL_Actualizar_trans_respuesta(Int32 p_secuencia,string p_respuesta)
        {
            OracleCommand cmd = new OracleCommand();

            try
            {
                string[] mensaje = p_respuesta.Split(',');
                
                using (OracleConnection ConexionOracle = new OracleConnection(cadenaConexionOracle))
                {
                    string sql = @"UPDATE ccl_cola_mensajes 
                                      set respuesta_todomovil = :pa_respuesta,
                                          id_todomovil = :pa_idtodomovil
                                    where secuencia=" + p_secuencia.ToString(); 

                    cmd.CommandText = sql;
                    cmd.Connection = ConexionOracle;
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("pa_respuesta", OracleDbType.Varchar2, 100).Value = mensaje[0].Trim();
                    cmd.Parameters.Add("pa_idtodomovil", OracleDbType.Varchar2, 100).Value = mensaje[1].Trim();
                    ConexionOracle.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en " + ex.TargetSite + " : " + ex.Message);
            }
        }

        public void CCL_expirar_peticiones_viejas()
        {
            OracleCommand cmd = new OracleCommand();
            try
            {
                using (OracleConnection ConexionOracle = new OracleConnection(cadenaConexionOracle))
                {
                    string sql = @"UPDATE ccl_cola_mensajes 
                                      set expirado_b = 'S'
                                    Where enviado_b = 'N' 
                                      and expirado_b = 'N' 
                                      and origen in ('TJDB','TJDBBV','NUEVALAZOS','TOKENFET','BIENV','CUMPL','AVISO', 'CTAMSN')";

                    cmd.CommandText = sql;
                    cmd.Connection = ConexionOracle;
                    cmd.CommandType = CommandType.Text;
                    ConexionOracle.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en " + ex.TargetSite + " : " + ex.Message);
            }
        }

        public DateTime CCL_Obtener_fechahora()
        {
            DateTime vl_retorno = DateTime.Now;

            OracleDataReader dr;
            OracleCommand cmd = new OracleCommand();

            try
            {
                using (OracleConnection ConexionOracle = new OracleConnection(cadenaConexionOracle))
                {
                    string sql = @"select sysdate fechahora_hoy 
                                     from dual";

                    cmd.CommandText = sql;
                    cmd.Connection = ConexionOracle;
                    cmd.CommandType = CommandType.Text;
                    ConexionOracle.Open();
                    dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        dr.Read();
                        vl_retorno = DateTime.Parse(dr["fechahora_hoy"].ToString());                        
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en " + ex.TargetSite + " : " + ex.Message);
            }

            return vl_retorno;
        }

        public String CCL_Obtener_parametro(string pa_prametro)
        {
            string vl_retorno = null;

            OracleDataReader dr;
            OracleCommand cmd = new OracleCommand();

            try
            {
                using (OracleConnection ConexionOracle = new OracleConnection(cadenaConexionOracle))
                {
                    string sql = @"select valor
                                     from ccl_parametros 
                                    where parametro='" +pa_prametro.Trim()+"'";

                    cmd.CommandText = sql;
                    cmd.Connection = ConexionOracle;
                    cmd.CommandType = CommandType.Text;
                    ConexionOracle.Open();
                    dr = cmd.ExecuteReader();

                    if (dr.HasRows)
                    {
                        dr.Read();
                        vl_retorno = dr["valor"].ToString();

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en " + ex.TargetSite + " : " + ex.Message);
            }

            return vl_retorno;
        }
    }
}
