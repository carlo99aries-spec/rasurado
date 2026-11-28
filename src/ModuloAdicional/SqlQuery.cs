using System;
using System.Data.SqlClient;
using Microsoft.VisualBasic;

namespace ModuloAdicional
{
	// Token: 0x0200003C RID: 60
	public class SqlQuery
	{
		// Token: 0x060014EC RID: 5356 RVA: 0x00187648 File Offset: 0x00185A48
		public object execQuery(string query)
		{
			SqlConnection sqlConnection = new SqlConnection(Tools.strConexionServerLocal);
			SqlCommand sqlCommand = sqlConnection.CreateCommand();
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction("execTransaction");
			sqlCommand.CommandTimeout = 30;
			sqlCommand.Transaction = sqlTransaction;
			object obj;
			try
			{
				sqlCommand.CommandText = query;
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
						ModuloAdicional.main.Trace("SQL EX " + ex.Message + " :: " + (query.Length > 160 ? query.Substring(0, 160) : query));
						obj = 0;
					}
				}
			}
			return obj;
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x00187788 File Offset: 0x00185B88
		public object execReader(string query)
		{
			SqlConnection sqlConnection = new SqlConnection(Tools.strConexionServerLocal);
			SqlCommand sqlCommand = sqlConnection.CreateCommand();
			sqlCommand.CommandTimeout = 30;
			object obj;
			try
			{
				sqlConnection.Open();
				sqlCommand.CommandText = query;
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				obj = sqlDataReader;
			}
			catch (Exception ex)
			{
				ModuloAdicional.main.Trace("SQL EX " + ex.Message + " :: " + (query.Length > 160 ? query.Substring(0, 160) : query));
				obj = 0;
			}
			return obj;
		}
	}
}
