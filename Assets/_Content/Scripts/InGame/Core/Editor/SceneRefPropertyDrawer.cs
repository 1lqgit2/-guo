using UnityEditor;
using UnityEngine;

namespace _Content.InGame.Core.Editor
{
	[CustomPropertyDrawer(typeof(SceneRef))]
	public class SceneRefPropertyDrawer: PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginProperty(position, label, property);
			var scenePathProperty = property.FindPropertyRelative("ScenePath");
			var oldScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePathProperty.stringValue);

			EditorGUI.BeginChangeCheck();
			var newScene = EditorGUI.ObjectField(position, oldScene, typeof(SceneAsset), false) as SceneAsset;

			if (EditorGUI.EndChangeCheck())
			{
				var newPath = AssetDatabase.GetAssetPath(newScene);
				scenePathProperty.stringValue = newPath;
			}
			EditorGUI.EndProperty();
		}
	
	}
}