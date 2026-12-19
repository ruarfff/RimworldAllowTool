using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace AllowTool {
	/// <summary>
	/// A place to store references to reflected fields and methods
	/// </summary>
	public class ReflectionHandler {
		public FieldInfo GizmoGridGizmoListField;
		public FieldInfo DraftControllerAutoUndrafterField;
		public FieldInfo DesignatorHasDesignateAllFloatMenuOptionField;
		public FieldInfo GenDrawLineMatMetaOverlay;
		public MethodInfo DesignatorGetDesignationMethod;
		public MethodInfo DesignatorGetRightClickFloatMenuOptionsMethod;
		public MethodInfo DesignationCategoryDefResolveDesignatorsMethod;

		internal void PrepareReflection() {
            GizmoGridGizmoListField = typeof(GizmoGridDrawer).GetField("gizmoList", BindingFlags.Static | BindingFlags.NonPublic);
            DesignatorGetDesignationMethod = typeof(Designator).GetMethod("get_Designation", AllowToolUtility.AllBindingFlags);
			DesignatorHasDesignateAllFloatMenuOptionField = typeof(Designator).GetField("hasDesignateAllFloatMenuOption", AllowToolUtility.AllBindingFlags);
			DesignatorGetRightClickFloatMenuOptionsMethod = typeof(Designator).GetMethod("get_RightClickFloatMenuOptions", AllowToolUtility.AllBindingFlags);
			DraftControllerAutoUndrafterField = typeof(Pawn_DraftController).GetField("autoUndrafter", AllowToolUtility.AllBindingFlags);
			DesignationCategoryDefResolveDesignatorsMethod = typeof(DesignationCategoryDef).GetMethod("ResolveDesignators", AllowToolUtility.AllBindingFlags);
			GenDrawLineMatMetaOverlay = typeof(GenDraw).GetField("LineMatMetaOverlay", BindingFlags.Static | BindingFlags.NonPublic);
			if (GizmoGridGizmoListField == null || GizmoGridGizmoListField.FieldType != typeof(List<Gizmo>)
				|| DesignatorGetDesignationMethod == null || DesignatorGetDesignationMethod.ReturnType != typeof(DesignationDef)
				|| DesignatorHasDesignateAllFloatMenuOptionField == null || DesignatorHasDesignateAllFloatMenuOptionField.FieldType != typeof(bool)
				|| DesignatorGetRightClickFloatMenuOptionsMethod == null || DesignatorGetRightClickFloatMenuOptionsMethod.ReturnType != typeof(IEnumerable<FloatMenuOption>)
				|| DraftControllerAutoUndrafterField == null || DraftControllerAutoUndrafterField.FieldType != typeof(AutoUndrafter)
				|| DesignationCategoryDefResolveDesignatorsMethod == null || DesignationCategoryDefResolveDesignatorsMethod.GetParameters().Length != 0
				|| GenDrawLineMatMetaOverlay == null || GenDrawLineMatMetaOverlay.FieldType != typeof(Material)
				) {
				AllowToolController.Logger.Error("Failed to reflect required members");
			}
		}
	}
}