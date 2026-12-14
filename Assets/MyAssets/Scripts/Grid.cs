using Unity.Mathematics;
using UnityEngine;

public class Grid : MonoBehaviour
{
	public Vector3 v3_GridSize = Vector3.zero;
	public int3 int3_DivisionNum = new int3(1, 1, 1); // グリッドの分割数

	#region デバッグ表示
	private void OnDrawGizmos()
	{
		//! 枠の描画
		// 常に表示の場合
		if (GridManager.name_LineDisplayMethod == GridManager.DisplayMethod.Always)
		{

		}
		// そこに居る場合のみ表示の場合
		else if (GridManager.name_LineDisplayMethod == GridManager.DisplayMethod.Here)
		{

		}
		// 自分がいるグリッドと周辺グリッドのみ表示の場合
		else if (GridManager.name_LineDisplayMethod == GridManager.DisplayMethod.Neighborhood)
		{

		}

		//! 塗りつぶし描画
		// 常に表示の場合
		if (GridManager.name_FillDisplayMethod == GridManager.DisplayMethod.Always)
		{

		}
		// そこに居る場合のみ表示の場合
		else if (GridManager.name_FillDisplayMethod == GridManager.DisplayMethod.Here)
		{

		}
		// 自分がいるグリッドと周辺グリッドのみ表示の場合
		else if (GridManager.name_FillDisplayMethod == GridManager.DisplayMethod.Neighborhood)
		{

		}
	}

	// 選択中のみ表示の場合
	private void OnDrawGizmosSelected()
	{
		//! 枠の描画
		if(GridManager.name_LineDisplayMethod == GridManager.DisplayMethod.Selected)
		{
			// アクセント表示の基準が選択中の場合
			if(GridManager.name_AccentDisplayMethod == GridManager.AccentDisplayMethod.Selected)
			{

			}
			// アクセント表示の基準が自分がそこに居る場合のみの場合
			else if (GridManager.name_AccentDisplayMethod == GridManager.AccentDisplayMethod.Here)
			{

			}
			// アクセント表示の基準が自分がいるグリッドと周辺グリッドのみの場合
			else if (GridManager.name_AccentDisplayMethod == GridManager.AccentDisplayMethod.Neighborhood)
			{

			}
		}
		//! 塗りつぶし描画
		if (GridManager.name_FillDisplayMethod == GridManager.DisplayMethod.Selected)
		{
			// アクセント表示の基準が選択中の場合
			if (GridManager.name_AccentDisplayMethod == GridManager.AccentDisplayMethod.Selected)
			{

			}
			// アクセント表示の基準が自分がそこに居る場合のみの場合
			else if (GridManager.name_AccentDisplayMethod == GridManager.AccentDisplayMethod.Here)
			{

			}
			// アクセント表示の基準が自分がいるグリッドと周辺グリッドのみの場合
			else if (GridManager.name_AccentDisplayMethod == GridManager.AccentDisplayMethod.Neighborhood)
			{

			}
		}
	}
	#endregion デバッグ表示
}
