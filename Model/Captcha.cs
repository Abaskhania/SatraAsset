using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace ASPSnippets.Core.Captcha;

[Serializable]
public class Captcha
{
	private string Expression { get; set; }

	public string ImageData { get; set; }

	public string Cipher { get; set; }

	[JsonConverter(typeof(EnumConverter))]
	public Mode Mode { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public float FontSize { get; set; }

	public string FontColor { get; set; }

	public string BackgroundColor { get; set; }

	public Captcha(int width = 100, int height = 40, float fontSize = 20f, string fontColor = "#FFFFFF", string backgroundColor = "#61028D", Mode mode = Mode.AlphaNumeric)
	{
		dynamic val = GenerateNewExpression(mode);
		Cipher = val.Cipher;
		Expression = val.Expression;
		Width = width;
		Height = height;
		FontSize = fontSize;
		FontColor = fontColor;
		BackgroundColor = backgroundColor;
		Mode = mode;
		ImageData = GenerateCaptcha();
	}

	public bool IsValid(string answer)
	{
		if (Mode != Mode.Arithmetic)
		{
			return answer == Decrypt(Cipher);
		}
		int.TryParse(answer, out var result);
		int.TryParse(Decrypt(Cipher), out var result2);
		return result2 == result;
	}

	private string GenerateCaptcha()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		Bitmap val = new Bitmap(Width, Height, (PixelFormat)139273);
		try
		{
			Graphics val2 = Graphics.FromImage((Image)(object)val);
			try
			{
				Color color = ColorTranslator.FromHtml(FontColor);
				Brush val3 = (Brush)new SolidBrush(color);
				val2.Clear(Color.White);
				val2.TextRenderingHint = (TextRenderingHint)4;
				val2.Clear(ColorTranslator.FromHtml(BackgroundColor));
				val2.FillRectangle((Brush)new HatchBrush((HatchStyle)3, Color.Black, Color.Transparent), val2.ClipBounds);
				val2.FillRectangle((Brush)new HatchBrush((HatchStyle)2, Color.Black, Color.Transparent), val2.ClipBounds);
				Font val4 = new Font("Times New Roman", FontSize, (FontStyle)1);
				try
				{
					val2.DrawString(Expression, val4, val3, 7f, 7f);
					using MemoryStream memoryStream = new MemoryStream();
					((Image)val).Save((Stream)memoryStream, ImageFormat.Png);
					return "data:image/png;base64," + Convert.ToBase64String(memoryStream.ToArray());
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public object GenerateNewExpression(Mode mode)
	{
		Random random = new Random();
		int count = 6;
		string element = "";
		switch (mode)
		{
		case Mode.AlphaNumeric:
			element = "ABCDEFGHJKLMNPQRSTUVWXYZ0123456789";
			goto default;
		case Mode.Alphabets:
			element = "ABCDEFGHJKLMNPQRSTUVWXYZ";
			goto default;
		case Mode.Numeric:
			element = "0123456789";
			goto default;
		default:
		{
			string text = new string((from s in Enumerable.Repeat(element, count)
				select s[random.Next(s.Length)]).ToArray());
			return new
			{
				Expression = text,
				Cipher = Encrypt(text)
			};
		}
		case Mode.Arithmetic:
		{
			int num = GenerateRandomNumber(13, 23);
			int num2 = GenerateRandomNumber(1, 16);
			return new
			{
				Expression = num + "+" + num2,
				Cipher = Encrypt((num + num2).ToString())
			};
		}
		}
	}

	private int GenerateRandomNumber(int min, int max)
	{
		Random random = new Random();
		return random.Next(min, max);
	}

	private string Encrypt(string plainText)
	{
		string s = "$ASPcAwSNI55PPEoTSa0ODw#";
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		byte[] bytes2 = Encoding.UTF8.GetBytes(plainText);
		using Aes aes = Aes.Create();
		aes.Key = bytes;
		aes.Mode = CipherMode.ECB;
		aes.Padding = PaddingMode.PKCS7;
		byte[] inArray = null;
		using (ICryptoTransform cryptoTransform = aes.CreateEncryptor())
		{
			inArray = cryptoTransform.TransformFinalBlock(bytes2, 0, bytes2.Length);
		}
		return Convert.ToBase64String(inArray);
	}

	private string Decrypt(string encryptedText)
	{
		string s = "$ASPcAwSNI55PPEoTSa0ODw#";
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		byte[] array = Convert.FromBase64String(encryptedText);
		using Aes aes = Aes.Create();
		aes.Key = bytes;
		aes.Mode = CipherMode.ECB;
		aes.Padding = PaddingMode.PKCS7;
		byte[] bytes2 = null;
		using (ICryptoTransform cryptoTransform = aes.CreateDecryptor())
		{
			bytes2 = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		}
		return Encoding.UTF8.GetString(bytes2);
	}
}
