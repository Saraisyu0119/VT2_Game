using UnityEngine;

public static class GridManager
{
	//? 表示基準
	public enum DisplayMethod
	{
		None,
		Always,					// 常に表示
		Selected,				// 選択中のみ表示
		Here,					// そこに居る場合のみ表示
		Neighborhood,	//自分がいるグリッドと周辺グリッドのみ表示
	}

	//? アクセント表示基準
	public enum AccentDisplayMethod
	{
		None,
		Selected,               // 選択中のみ表示
		Here,                   // そこに居る場合のみ表示
		Neighborhood,   //自分がいるグリッドと周辺グリッドのみ表示
	}

	public static AccentDisplayMethod name_AccentDisplayMethod = AccentDisplayMethod.None; //? アクセントの基準
	public static DisplayMethod name_LineDisplayMethod = DisplayMethod.None; //? 枠の描画基準
	public static Color color_GridLine = Color.darkRed; //? 枠の描画色（通常）
	public static Color color_GridLineAccent = Color.red; //? 枠の描画色（アクセント）
	public static DisplayMethod name_FillDisplayMethod = DisplayMethod.None; //? 塗りつぶしの描画基準
	public static Color color_GridFill = Color.softGreen; //? 塗りつぶしの描画色（通常）
	public static Color color_GridFillAccenet = Color.greenYellow; //? 塗りつぶしの描画色（アクセント）
}
