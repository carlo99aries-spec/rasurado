using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional
{
	// Token: 0x02000002 RID: 2
	[StandardModule]
	internal sealed class aletras
	{
		// Token: 0x06000004 RID: 4 RVA: 0x0000D014 File Offset: 0x0000B414
		public static string Letras(string numero)
		{
			string text = "N";
			bool flag = Operators.CompareString(Strings.Mid(numero, 1, 1), "-", false) == 0;
			checked
			{
				string text2 = default(string);
				if (flag)
				{
					numero = Strings.Mid(numero, 2, numero.ToString().Length - 1).ToString();
					text2 = "MENOS ";
				}
				int length = numero.ToString().Length;
				for (int i = 1; i <= length; i++)
				{
					bool flag2 = Operators.CompareString(Strings.Mid(numero, 1, 1), "0", false) == 0;
					if (!flag2)
					{
						break;
					}
					numero = Strings.Trim(Strings.Mid(numero, 2, numero.ToString().Length).ToString());
					bool flag3 = Conversions.ToDouble(Strings.Trim(Conversions.ToString(numero.ToString().Length))) == 0.0;
					if (flag3)
					{
						text2 = "";
					}
				}
				int num = Strings.Len(numero);
				string text3 = default(string);
				string text4 = default(string);
				for (int j = 1; j <= num; j++)
				{
					bool flag4 = Operators.CompareString(Strings.Mid(numero, j, 1), ".", false) == 0;
					if (flag4)
					{
						text = "S";
					}
					else
					{
						bool flag5 = Operators.CompareString(text, "N", false) == 0;
						if (flag5)
						{
							text3 += Strings.Mid(numero, j, 1);
						}
						else
						{
							text4 += Strings.Mid(numero, j, 1);
						}
					}
				}
				bool flag6 = Strings.Len(text4) == 1;
				if (flag6)
				{
					text4 += "0";
				}
				text = "N";
				bool flag7 = Conversion.Val(numero) <= 999999999.0;
				string text8;
				if (flag7)
				{
					int num2 = Strings.Len(text3);
					for (int j = num2; j >= 1; j += -1)
					{
						int num3 = Strings.Len(text3) - (j - 1);
						switch (j)
						{
						case 1:
						case 4:
						case 7:
						{
							string text5 = Strings.Mid(text3, num3, 1);
							uint num4 = PrivateImplementationDetails.ComputeStringHash(text5);
							if (num4 <= 856466825U)
							{
								if (num4 <= 822911587U)
								{
									if (num4 != 806133968U)
									{
										if (num4 == 822911587U)
										{
											if (Operators.CompareString(text5, "4", false) == 0)
											{
												bool flag8 = Operators.CompareString(text, "N", false) == 0;
												if (flag8)
												{
													text2 += "cuatro ";
												}
											}
										}
									}
									else if (Operators.CompareString(text5, "5", false) == 0)
									{
										bool flag9 = Operators.CompareString(text, "N", false) == 0;
										if (flag9)
										{
											text2 += "cinco ";
										}
									}
								}
								else if (num4 != 839689206U)
								{
									if (num4 == 856466825U)
									{
										if (Operators.CompareString(text5, "6", false) == 0)
										{
											bool flag10 = Operators.CompareString(text, "N", false) == 0;
											if (flag10)
											{
												text2 += "seis ";
											}
										}
									}
								}
								else if (Operators.CompareString(text5, "7", false) == 0)
								{
									bool flag11 = Operators.CompareString(text, "N", false) == 0;
									if (flag11)
									{
										text2 += "siete ";
									}
								}
							}
							else if (num4 <= 906799682U)
							{
								if (num4 != 873244444U)
								{
									if (num4 == 906799682U)
									{
										if (Operators.CompareString(text5, "3", false) == 0)
										{
											bool flag12 = Operators.CompareString(text, "N", false) == 0;
											if (flag12)
											{
												text2 += "tres ";
											}
										}
									}
								}
								else if (Operators.CompareString(text5, "1", false) == 0)
								{
									bool flag13 = Operators.CompareString(text, "N", false) == 0;
									if (flag13)
									{
										bool flag14 = j == 1;
										if (flag14)
										{
											text2 += "uno ";
										}
										else
										{
											text2 += "un ";
										}
									}
								}
							}
							else if (num4 != 923577301U)
							{
								if (num4 != 1007465396U)
								{
									if (num4 == 1024243015U)
									{
										if (Operators.CompareString(text5, "8", false) == 0)
										{
											bool flag15 = Operators.CompareString(text, "N", false) == 0;
											if (flag15)
											{
												text2 += "ocho ";
											}
										}
									}
								}
								else if (Operators.CompareString(text5, "9", false) == 0)
								{
									bool flag16 = Operators.CompareString(text, "N", false) == 0;
									if (flag16)
									{
										text2 += "nueve ";
									}
								}
							}
							else if (Operators.CompareString(text5, "2", false) == 0)
							{
								bool flag17 = Operators.CompareString(text, "N", false) == 0;
								if (flag17)
								{
									text2 += "dos ";
								}
							}
							break;
						}
						case 2:
						case 5:
						case 8:
						{
							string text6 = Strings.Mid(text3, num3, 1);
							uint num4 = PrivateImplementationDetails.ComputeStringHash(text6);
							if (num4 <= 856466825U)
							{
								if (num4 <= 822911587U)
								{
									if (num4 != 806133968U)
									{
										if (num4 == 822911587U)
										{
											if (Operators.CompareString(text6, "4", false) == 0)
											{
												bool flag18 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
												if (flag18)
												{
													text2 += "cuarenta ";
													text = "S";
												}
												else
												{
													text2 += "cuarenta y ";
													text = "N";
												}
											}
										}
									}
									else if (Operators.CompareString(text6, "5", false) == 0)
									{
										bool flag19 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
										if (flag19)
										{
											text2 += "cincuenta ";
											text = "S";
										}
										else
										{
											text2 += "cincuenta y ";
											text = "N";
										}
									}
								}
								else if (num4 != 839689206U)
								{
									if (num4 == 856466825U)
									{
										if (Operators.CompareString(text6, "6", false) == 0)
										{
											bool flag20 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
											if (flag20)
											{
												text2 += "sesenta ";
												text = "S";
											}
											else
											{
												text2 += "sesenta y ";
												text = "N";
											}
										}
									}
								}
								else if (Operators.CompareString(text6, "7", false) == 0)
								{
									bool flag21 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
									if (flag21)
									{
										text2 += "setenta ";
										text = "S";
									}
									else
									{
										text2 += "setenta y ";
										text = "N";
									}
								}
							}
							else if (num4 <= 906799682U)
							{
								if (num4 != 873244444U)
								{
									if (num4 == 906799682U)
									{
										if (Operators.CompareString(text6, "3", false) == 0)
										{
											bool flag22 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
											if (flag22)
											{
												text2 += "treinta ";
												text = "S";
											}
											else
											{
												text2 += "treinta y ";
												text = "N";
											}
										}
									}
								}
								else if (Operators.CompareString(text6, "1", false) == 0)
								{
									bool flag23 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
									if (flag23)
									{
										text = "S";
										text2 += "diez ";
									}
									bool flag24 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "1", false) == 0;
									if (flag24)
									{
										text = "S";
										text2 += "once ";
									}
									bool flag25 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "2", false) == 0;
									if (flag25)
									{
										text = "S";
										text2 += "doce ";
									}
									bool flag26 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "3", false) == 0;
									if (flag26)
									{
										text = "S";
										text2 += "trece ";
									}
									bool flag27 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "4", false) == 0;
									if (flag27)
									{
										text = "S";
										text2 += "catorce ";
									}
									bool flag28 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "5", false) == 0;
									if (flag28)
									{
										text = "S";
										text2 += "quince ";
									}
									bool flag29 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "5", false) > 0;
									if (flag29)
									{
										text = "N";
										text2 += "dieci";
									}
								}
							}
							else if (num4 != 923577301U)
							{
								if (num4 != 1007465396U)
								{
									if (num4 == 1024243015U)
									{
										if (Operators.CompareString(text6, "8", false) == 0)
										{
											bool flag30 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
											if (flag30)
											{
												text2 += "ochenta ";
												text = "S";
											}
											else
											{
												text2 += "ochenta y ";
												text = "N";
											}
										}
									}
								}
								else if (Operators.CompareString(text6, "9", false) == 0)
								{
									bool flag31 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
									if (flag31)
									{
										text2 += "noventa ";
										text = "S";
									}
									else
									{
										text2 += "noventa y ";
										text = "N";
									}
								}
							}
							else if (Operators.CompareString(text6, "2", false) == 0)
							{
								bool flag32 = Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0;
								if (flag32)
								{
									text2 += "veinte ";
									text = "S";
								}
								else
								{
									text2 += "veinti";
									text = "N";
								}
							}
							break;
						}
						case 3:
						case 6:
						case 9:
						{
							string text7 = Strings.Mid(text3, num3, 1);
							uint num4 = PrivateImplementationDetails.ComputeStringHash(text7);
							if (num4 <= 856466825U)
							{
								if (num4 <= 822911587U)
								{
									if (num4 != 806133968U)
									{
										if (num4 == 822911587U)
										{
											if (Operators.CompareString(text7, "4", false) == 0)
											{
												text2 += "cuatrocientos ";
											}
										}
									}
									else if (Operators.CompareString(text7, "5", false) == 0)
									{
										text2 += "quinientos ";
									}
								}
								else if (num4 != 839689206U)
								{
									if (num4 == 856466825U)
									{
										if (Operators.CompareString(text7, "6", false) == 0)
										{
											text2 += "seiscientos ";
										}
									}
								}
								else if (Operators.CompareString(text7, "7", false) == 0)
								{
									text2 += "setecientos ";
								}
							}
							else if (num4 <= 906799682U)
							{
								if (num4 != 873244444U)
								{
									if (num4 == 906799682U)
									{
										if (Operators.CompareString(text7, "3", false) == 0)
										{
											text2 += "trescientos ";
										}
									}
								}
								else if (Operators.CompareString(text7, "1", false) == 0)
								{
									bool flag33 = (Operators.CompareString(Strings.Mid(text3, num3 + 1, 1), "0", false) == 0) & (Operators.CompareString(Strings.Mid(text3, num3 + 2, 1), "0", false) == 0);
									if (flag33)
									{
										text2 += "cien ";
									}
									else
									{
										text2 += "ciento ";
									}
								}
							}
							else if (num4 != 923577301U)
							{
								if (num4 != 1007465396U)
								{
									if (num4 == 1024243015U)
									{
										if (Operators.CompareString(text7, "8", false) == 0)
										{
											text2 += "ochocientos ";
										}
									}
								}
								else if (Operators.CompareString(text7, "9", false) == 0)
								{
									text2 += "novecientos ";
								}
							}
							else if (Operators.CompareString(text7, "2", false) == 0)
							{
								text2 += "doscientos ";
							}
							break;
						}
						}
						bool flag34 = j == 4;
						if (flag34)
						{
							bool flag35 = (Operators.CompareString(Strings.Mid(text3, 6, 1), "0", false) != 0) | (Operators.CompareString(Strings.Mid(text3, 5, 1), "0", false) != 0) | (Operators.CompareString(Strings.Mid(text3, 4, 1), "0", false) != 0) | ((Operators.CompareString(Strings.Mid(text3, 6, 1), "0", false) == 0) & (Operators.CompareString(Strings.Mid(text3, 5, 1), "0", false) == 0) & (Operators.CompareString(Strings.Mid(text3, 4, 1), "0", false) == 0) & (Strings.Len(text3) <= 6));
							if (flag35)
							{
								text2 += "mil ";
							}
						}
						bool flag36 = j == 7;
						if (flag36)
						{
							bool flag37 = (Strings.Len(text3) == 7) & (Operators.CompareString(Strings.Mid(text3, 1, 1), "1", false) == 0);
							if (flag37)
							{
								text2 += "millón ";
							}
							else
							{
								text2 += "millones ";
							}
						}
					}
					bool flag38 = Operators.CompareString(text4, "", false) != 0;
					if (flag38)
					{
						text8 = text2.ToString().ToUpper() + "PESOS CON " + text4 + "/100 M.N.";
					}
					else
					{
						text8 = text2.ToString().ToUpper() + "PESOS CON 00/100 M.N.";
					}
				}
				else
				{
					text8 = "";
				}
				return text8;
			}
		}
	}
}



