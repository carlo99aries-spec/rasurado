using System;
using System.Data.SqlClient;
using Microsoft.VisualBasic;

namespace ModuloAdicional
{
	// Token: 0x0200003D RID: 61
	public class SqlQuery_Conn
	{
		// Token: 0x060014EF RID: 5359 RVA: 0x00187808 File Offset: 0x00185C08
		public object execQuery_conn(string query_conn)
		{
			SqlConnection sqlConnection = new SqlConnection(Conn_Local.strConexionServerLocal_Local_Modulo_DBO);
			SqlCommand sqlCommand = sqlConnection.CreateCommand();
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction("execTransaction");
			sqlCommand.CommandTimeout = 30;
			sqlCommand.Transaction = sqlTransaction;
			object obj;
			try
			{
				sqlCommand.CommandText = query_conn;
				sqlCommand.ExecuteNonQuery();
				sqlTransaction.Commit();
				sqlConnection.Close();
				obj = 1;
			}
			catch (Exception ex)
			{
				sqlConnection.Close();
				try
				{
					sqlTransaction.Rollback();
				}
				catch (Exception ex2)
				{
				}
				bool flag = ex.Message.Contains("'UNIQUE KEY'");
				if (flag)
				{
					Interaction.MsgBox("Ya existe un Registro con el Mismo Código", MsgBoxStyle.Information, null);
					obj = -1;
				}
				else
				{
					bool flag2 = ex.Message.Contains("'vchNombre_UNIQUE'");
					if (flag2)
					{
						Interaction.MsgBox("Ya existe un Registro con el Mismo Nombre", MsgBoxStyle.Information, null);
						obj = -2;
					}
					else
					{
						ModuloAdicional.main.Trace("SQL EX " + ex.Message + " :: " + (query_conn.Length > 160 ? query_conn.Substring(0, 160) : query_conn));
						obj = 0;
					}
				}
			}
			return obj;
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x00187948 File Offset: 0x00185D48
		public object execReader_conn(string query_conn)
		{
			SqlConnection sqlConnection = new SqlConnection(Conn_Local.strConexionServerLocal_Local_Modulo_DBO);
			SqlCommand sqlCommand = sqlConnection.CreateCommand();
			sqlCommand.CommandTimeout = 30;
			object obj;
			try
			{
				sqlConnection.Open();
				sqlCommand.CommandText = query_conn;
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				obj = sqlDataReader;
			}
			catch (Exception ex)
			{
				ModuloAdicional.main.Trace("SQL EX " + ex.Message + " :: " + (query_conn.Length > 160 ? query_conn.Substring(0, 160) : query_conn));
				obj = 0;
			}
			return obj;
		}
	}
}
