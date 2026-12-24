namespace D3Core;

public static class SaveCrypto
{
	private const uint Key0 = 784965659u;

	private const uint Key1 = 811569880u;

	public static byte[] Decrypt(byte[] data)
	{
		byte[] array = new byte[data.Length];
		uint num = 784965659u;
		uint num2 = 811569880u;
		for (int i = 0; i < data.Length; i++)
		{
			byte b = data[i];
			array[i] = (byte)(b ^ (num & 0xFF));
			num = (num >> 8) | ((num2 & 0xFF) << 24);
			num2 = (num2 >> 8) | (uint)(b << 24);
		}
		return array;
	}

	public static byte[] Encrypt(byte[] plain)
	{
		byte[] array = new byte[plain.Length];
		uint num = 784965659u;
		uint num2 = 811569880u;
		for (int i = 0; i < plain.Length; i++)
		{
			byte b = (array[i] = (byte)(plain[i] ^ (num & 0xFF)));
			num = (num >> 8) | ((num2 & 0xFF) << 24);
			num2 = (num2 >> 8) | (uint)(b << 24);
		}
		return array;
	}
}
