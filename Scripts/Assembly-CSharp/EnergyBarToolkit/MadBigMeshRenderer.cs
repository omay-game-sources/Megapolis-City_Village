using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class MadBigMeshRenderer : MonoBehaviour
	{
		private MadPanel panel;

		private MadList<Vector3> vertices;

		private MadList<Color32> colors;

		private MadList<Vector2> uv;

		private MadList<MadList<int>> triangleList;

		private MadObjectPool<MadList<int>> trianglesPool;

		[SerializeField]
		private List<MadDrawCall> drawCalls;

		private int nextDrawCall;

		private Vector3[] cornersWorker;

		private void OnEnable()
		{
		}

		private MadDrawCall NextDrawCall()
		{
			return null;
		}

		private void DrawCallsFinalize()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void DrawOnMultipleDrawCalls(List<List<MadSprite>> batchedSprites)
		{
		}

		private void DrawOnSingleDrawCall(List<List<MadSprite>> batchedSprites)
		{
		}

		private void OnDestroy()
		{
		}

		private List<MadSprite> VisibleSprites(ICollection<MadSprite> sprites)
		{
			return null;
		}

		private bool SpriteVisible(MadSprite sprite)
		{
			return false;
		}

		private bool VisibleOnCameraAny(Vector3[] corners, Camera cam)
		{
			return false;
		}

		private bool VisibleOnCamera(Vector3 corner, Camera cam)
		{
			return false;
		}

		private void SortByGUIDepth(List<MadSprite> sprites)
		{
		}

		private void SortByZ(List<MadSprite> sprites)
		{
		}

		private List<List<MadSprite>> Batch(List<MadSprite> sprites)
		{
			return null;
		}

		private bool CanBatch(MadSprite a, MadSprite b)
		{
			return false;
		}
	}
}
