using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_Common
{
	public class CreateUIElements : MonoBehaviour
	{
		private static Sprite sprite_background;

		private static Sprite sprite_UISprite;

		private static Sprite sprite_checkmark;

		private static Sprite sprite_dropDownArrow;

		private static Sprite sprite_UIMask;

		private static Sprite sprite_inputFieldBackground;

		private static Sprite sprite_knob;

		private void Start()
		{
			UICreator.Resources getStandardResources = UICreator.GetStandardResources;
			sprite_background = getStandardResources.background;
			sprite_UISprite = getStandardResources.standard;
			sprite_checkmark = getStandardResources.checkmark;
			sprite_dropDownArrow = getStandardResources.dropdown;
			sprite_UIMask = getStandardResources.mask;
			sprite_inputFieldBackground = getStandardResources.inputField;
			sprite_knob = getStandardResources.knob;
			GameObject obj_parent = AddCanvas();
			AddText(obj_parent, Vector2.zero, "Text");
			AddImage(obj_parent, Vector2.zero, "Image");
			AddRawImage(obj_parent, Vector2.zero, "RawImage");
			AddButton(obj_parent, Vector2.zero, "Button");
			AddToggle(obj_parent, Vector2.zero, "Toggle");
			AddSlider(obj_parent, Vector2.zero, "Slider");
			AddScrollbar(obj_parent, Vector2.zero, "Scrollbar");
			AddDropdown(obj_parent, Vector2.zero, "Dropdown");
			AddInputField(obj_parent, Vector2.zero, "InputField");
			AddPanel(obj_parent, "Panel");
			AddScrollView(obj_parent, Vector2.zero, "Scroll View");
		}

		public static GameObject AddCanvas()
		{
			GameObject obj = new GameObject("Canvas")
			{
				layer = LayerMask.NameToLayer("UI")
			};
			Canvas canvas = obj.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 0;
			canvas.targetDisplay = 0;
			canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.None;
			canvas.pixelPerfect = false;
			CanvasScaler canvasScaler = obj.AddComponent<CanvasScaler>();
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
			canvasScaler.scaleFactor = 1f;
			canvasScaler.referencePixelsPerUnit = 100f;
			obj.AddComponent<GraphicRaycaster>();
			RectTransform component = obj.GetComponent<RectTransform>();
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.one;
			component.anchoredPosition = Vector2.zero;
			component.sizeDelta = Vector2.zero;
			return obj;
		}

		public static GameObject AddText(GameObject obj_parent, Vector2 pos, string text_name)
		{
			GameObject obj = new GameObject(text_name);
			obj.transform.SetParent(obj_parent.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = obj.AddComponent<RectTransform>();
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector2(160f, 30f);
			Text text = obj.AddComponent<Text>();
			text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			text.text = "New Text";
			float num = 10f / 51f;
			text.color = new Color(num, num, num, 1f);
			return obj;
		}

		public static GameObject AddImage(GameObject obj_parent, Vector2 pos, string image_name)
		{
			GameObject obj = new GameObject(image_name);
			obj.transform.SetParent(obj_parent.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = obj.AddComponent<RectTransform>();
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector2(100f, 100f);
			obj.AddComponent<Image>().color = Color.white;
			return obj;
		}

		public static GameObject AddRawImage(GameObject obj_parent, Vector2 pos, string image_name)
		{
			GameObject obj = new GameObject(image_name);
			obj.transform.SetParent(obj_parent.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = obj.AddComponent<RectTransform>();
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector2(100f, 100f);
			obj.AddComponent<RawImage>();
			return obj;
		}

		public static GameObject AddButton(GameObject obj_parent, Vector2 pos, string button_name)
		{
			GameObject gameObject = new GameObject(button_name);
			gameObject.transform.SetParent(obj_parent.transform);
			gameObject.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector2(160f, 30f);
			Image image = gameObject.AddComponent<Image>();
			image.color = Color.white;
			image.sprite = sprite_UISprite;
			image.type = Image.Type.Sliced;
			gameObject.AddComponent<Button>().targetGraphic = image;
			GameObject obj = new GameObject("Text");
			obj.transform.SetParent(gameObject.transform);
			RectTransform rectTransform2 = obj.AddComponent<RectTransform>();
			rectTransform2.anchorMin = Vector2.zero;
			rectTransform2.anchorMax = Vector2.one;
			rectTransform2.anchoredPosition = Vector3.zero;
			rectTransform2.sizeDelta = Vector2.zero;
			Text text = obj.AddComponent<Text>();
			text.color = Color.black;
			text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			text.text = "Button";
			text.alignment = TextAnchor.MiddleCenter;
			return gameObject;
		}

		public static GameObject AddToggle(GameObject obj_parent, Vector2 pos, string toggle_name)
		{
			GameObject gameObject = new GameObject(toggle_name);
			gameObject.transform.SetParent(obj_parent.transform);
			gameObject.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector3(160f, 20f);
			Toggle toggle = gameObject.AddComponent<Toggle>();
			GameObject gameObject2 = new GameObject("Background");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform2 = gameObject2.AddComponent<RectTransform>();
			rectTransform2.anchorMin = new Vector2(0f, 1f);
			rectTransform2.anchorMax = new Vector2(0f, 1f);
			rectTransform2.anchoredPosition = new Vector2(10f, -10f);
			rectTransform2.sizeDelta = new Vector2(20f, 20f);
			Image image = gameObject2.AddComponent<Image>();
			image.type = Image.Type.Sliced;
			image.sprite = sprite_UISprite;
			GameObject obj = new GameObject("Checkmark");
			obj.transform.SetParent(gameObject2.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform3 = obj.AddComponent<RectTransform>();
			rectTransform3.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform3.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform3.anchoredPosition = Vector2.zero;
			rectTransform3.sizeDelta = new Vector2(20f, 20f);
			Image image2 = obj.AddComponent<Image>();
			image2.sprite = sprite_checkmark;
			GameObject obj2 = new GameObject("Label");
			obj2.transform.SetParent(gameObject.transform);
			RectTransform rectTransform4 = obj2.AddComponent<RectTransform>();
			rectTransform4.anchorMin = Vector2.zero;
			rectTransform4.anchorMax = Vector2.one;
			rectTransform4.offsetMin = new Vector2(23f, 1f);
			rectTransform4.offsetMax = new Vector2(-5f, -2f);
			Text text = obj2.AddComponent<Text>();
			text.text = toggle_name;
			text.color = Color.black;
			text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			toggle.targetGraphic = image;
			toggle.graphic = image2;
			return gameObject;
		}

		public static GameObject AddSlider(GameObject obj_parent, Vector2 pos, string slider_name)
		{
			GameObject gameObject = new GameObject(slider_name);
			gameObject.transform.SetParent(obj_parent.transform);
			gameObject.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector2(160f, 20f);
			Slider slider = gameObject.AddComponent<Slider>();
			GameObject obj = new GameObject("Background");
			obj.transform.SetParent(gameObject.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform2 = obj.AddComponent<RectTransform>();
			rectTransform2.anchorMin = new Vector2(0f, 0.25f);
			rectTransform2.anchorMax = new Vector2(1f, 0.75f);
			rectTransform2.anchoredPosition = Vector2.zero;
			rectTransform2.sizeDelta = Vector2.zero;
			Image image = obj.AddComponent<Image>();
			image.sprite = sprite_background;
			image.type = Image.Type.Sliced;
			GameObject gameObject2 = new GameObject("Fill Area");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform3 = gameObject2.AddComponent<RectTransform>();
			rectTransform3.anchorMin = new Vector2(0f, 0.25f);
			rectTransform3.anchorMax = new Vector2(1f, 0.75f);
			rectTransform3.anchoredPosition = new Vector3(-5f, 0f, 0f);
			rectTransform3.sizeDelta = new Vector2(-20f, 0f);
			GameObject obj2 = new GameObject("Fill");
			obj2.transform.SetParent(gameObject2.transform);
			obj2.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform4 = obj2.AddComponent<RectTransform>();
			rectTransform4.anchorMin = new Vector2(0f, 0f);
			rectTransform4.anchorMax = new Vector2(0f, 1f);
			rectTransform4.anchoredPosition = Vector2.zero;
			rectTransform4.sizeDelta = new Vector2(10f, 0f);
			Image image2 = obj2.AddComponent<Image>();
			image.sprite = sprite_UISprite;
			image2.type = Image.Type.Sliced;
			GameObject gameObject3 = new GameObject("Handle Slide Area");
			gameObject3.transform.SetParent(gameObject.transform);
			gameObject3.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform5 = gameObject3.AddComponent<RectTransform>();
			rectTransform5.anchorMin = Vector2.zero;
			rectTransform5.anchorMax = new Vector2(1f, 1f);
			rectTransform5.anchoredPosition = Vector2.zero;
			rectTransform5.sizeDelta = new Vector2(-20f, 0f);
			GameObject obj3 = new GameObject("Handle");
			obj3.transform.SetParent(gameObject3.transform);
			obj3.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform6 = obj3.AddComponent<RectTransform>();
			rectTransform6.anchorMin = Vector2.zero;
			rectTransform6.anchorMax = new Vector2(0f, 1f);
			rectTransform6.anchoredPosition = Vector2.zero;
			rectTransform6.sizeDelta = new Vector2(20f, 0f);
			Image image3 = obj3.AddComponent<Image>();
			image3.sprite = sprite_knob;
			slider.targetGraphic = image3;
			slider.fillRect = rectTransform4;
			slider.handleRect = rectTransform6;
			return gameObject;
		}

		public static GameObject AddScrollbar(GameObject obj_parent, Vector2 pos, string scrollbar_name)
		{
			GameObject gameObject = new GameObject(scrollbar_name);
			gameObject.transform.SetParent(obj_parent.transform);
			gameObject.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector3(160f, 20f);
			Image image = gameObject.AddComponent<Image>();
			image.sprite = sprite_background;
			image.type = Image.Type.Sliced;
			Scrollbar scrollbar = gameObject.AddComponent<Scrollbar>();
			GameObject gameObject2 = new GameObject("Sliding Area");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform2 = gameObject2.AddComponent<RectTransform>();
			rectTransform2.anchoredPosition = Vector2.zero;
			rectTransform2.anchorMin = Vector2.zero;
			rectTransform2.anchorMax = Vector2.one;
			rectTransform2.sizeDelta = new Vector2(-20f, -20f);
			GameObject obj = new GameObject("Handle");
			obj.transform.SetParent(gameObject2.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform3 = obj.AddComponent<RectTransform>();
			rectTransform3.anchorMin = Vector2.zero;
			rectTransform3.anchorMax = new Vector2(0.2f, 1f);
			rectTransform3.anchoredPosition = Vector2.zero;
			rectTransform3.sizeDelta = new Vector2(20f, 20f);
			Image image2 = obj.AddComponent<Image>();
			image2.sprite = sprite_UISprite;
			image2.type = Image.Type.Sliced;
			scrollbar.targetGraphic = image2;
			scrollbar.handleRect = rectTransform3;
			return gameObject;
		}

		public static GameObject AddDropdown(GameObject obj_parent, Vector2 pos, string drop_name)
		{
			GameObject gameObject = new GameObject(drop_name);
			gameObject.transform.SetParent(obj_parent.transform);
			gameObject.layer = LayerMask.NameToLayer("UI");
			gameObject.transform.localPosition = pos;
			gameObject.AddComponent<RectTransform>().sizeDelta = new Vector2(160f, 30f);
			Image image = gameObject.AddComponent<Image>();
			image.sprite = sprite_UISprite;
			image.type = Image.Type.Sliced;
			Dropdown dropdown = gameObject.AddComponent<Dropdown>();
			GameObject obj = new GameObject("Label");
			obj.transform.SetParent(gameObject.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = obj.AddComponent<RectTransform>();
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.anchoredPosition = new Vector2(-7.5f, -0.5f);
			rectTransform.sizeDelta = new Vector2(-35f, -13f);
			Text text = obj.AddComponent<Text>();
			text.color = Color.black;
			text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			text.text = "Option A";
			text.alignment = TextAnchor.MiddleLeft;
			GameObject obj2 = new GameObject("Arrow");
			obj2.transform.SetParent(gameObject.transform);
			obj2.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform2 = obj2.AddComponent<RectTransform>();
			rectTransform2.anchorMin = new Vector2(1f, 0.5f);
			rectTransform2.anchorMax = new Vector2(1f, 0.5f);
			rectTransform2.anchoredPosition = new Vector2(-15f, 0f);
			rectTransform2.sizeDelta = new Vector2(20f, 20f);
			obj2.AddComponent<Image>().sprite = sprite_dropDownArrow;
			GameObject gameObject2 = new GameObject("Template");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform3 = gameObject2.AddComponent<RectTransform>();
			rectTransform3.anchorMin = Vector2.zero;
			rectTransform3.anchorMax = new Vector2(1f, 0f);
			rectTransform3.anchoredPosition = new Vector2(0f, 2f);
			rectTransform3.pivot = new Vector2(0.5f, 1f);
			rectTransform3.sizeDelta = new Vector2(0f, 150f);
			Image image2 = gameObject2.AddComponent<Image>();
			image2.sprite = sprite_UISprite;
			image2.type = Image.Type.Sliced;
			ScrollRect scrollRect = gameObject2.AddComponent<ScrollRect>();
			scrollRect.horizontal = false;
			scrollRect.movementType = ScrollRect.MovementType.Clamped;
			GameObject gameObject3 = new GameObject("Viewport");
			gameObject3.transform.SetParent(gameObject2.transform);
			gameObject3.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform4 = gameObject3.AddComponent<RectTransform>();
			rectTransform4.anchorMin = Vector2.zero;
			rectTransform4.anchorMax = Vector2.one;
			rectTransform4.anchoredPosition = Vector2.zero;
			rectTransform4.pivot = new Vector2(0f, 1f);
			rectTransform4.sizeDelta = new Vector2(-18f, 0f);
			gameObject3.AddComponent<Mask>().showMaskGraphic = false;
			Image image3 = gameObject3.AddComponent<Image>();
			image3.sprite = sprite_UIMask;
			image3.type = Image.Type.Sliced;
			GameObject gameObject4 = new GameObject("Content");
			gameObject4.transform.SetParent(gameObject3.transform);
			gameObject4.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform5 = gameObject4.AddComponent<RectTransform>();
			rectTransform5.anchorMin = new Vector2(0f, 1f);
			rectTransform5.anchorMax = Vector2.one;
			rectTransform5.anchoredPosition = Vector2.zero;
			rectTransform5.pivot = new Vector2(0.5f, 1f);
			rectTransform5.sizeDelta = new Vector2(0f, 28f);
			GameObject gameObject5 = new GameObject("Item");
			gameObject5.transform.SetParent(gameObject4.transform);
			gameObject5.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform6 = gameObject5.AddComponent<RectTransform>();
			rectTransform6.anchorMin = new Vector2(0f, 0.5f);
			rectTransform6.anchorMax = new Vector2(1f, 0.5f);
			rectTransform6.anchoredPosition = Vector2.zero;
			rectTransform6.sizeDelta = new Vector2(0f, 20f);
			Toggle toggle = gameObject5.AddComponent<Toggle>();
			GameObject obj3 = new GameObject("Item Background");
			obj3.transform.SetParent(gameObject5.transform);
			obj3.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform7 = obj3.AddComponent<RectTransform>();
			rectTransform7.anchorMin = Vector2.zero;
			rectTransform7.anchorMax = Vector2.one;
			rectTransform7.anchoredPosition = Vector2.zero;
			rectTransform7.sizeDelta = Vector2.zero;
			Image targetGraphic = obj3.AddComponent<Image>();
			GameObject obj4 = new GameObject("Item Checkmark");
			obj4.transform.SetParent(gameObject5.transform);
			obj4.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform8 = obj4.AddComponent<RectTransform>();
			rectTransform8.anchorMin = new Vector2(0f, 0.5f);
			rectTransform8.anchorMax = new Vector2(0f, 0.5f);
			rectTransform8.anchoredPosition = new Vector2(10f, 0f);
			rectTransform8.sizeDelta = new Vector2(20f, 20f);
			Image image4 = obj4.AddComponent<Image>();
			image4.sprite = sprite_checkmark;
			GameObject obj5 = new GameObject("Item Label");
			obj5.transform.SetParent(gameObject5.transform);
			obj5.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform9 = obj5.AddComponent<RectTransform>();
			rectTransform9.anchorMin = Vector2.zero;
			rectTransform9.anchorMax = Vector2.one;
			rectTransform9.anchoredPosition = new Vector2(5f, -0.5f);
			rectTransform9.sizeDelta = new Vector2(-30f, -3f);
			Text text2 = obj5.AddComponent<Text>();
			float num = 10f / 51f;
			text2.color = new Color(num, num, num, 1f);
			text2.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			text2.text = "Option A";
			text2.alignment = TextAnchor.MiddleLeft;
			GameObject gameObject6 = AddScrollbar(gameObject2, Vector2.zero, "Scrollbar");
			RectTransform component = gameObject6.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(1f, 0f);
			component.anchorMax = Vector2.one;
			component.pivot = Vector2.one;
			component.anchoredPosition = Vector2.zero;
			component.sizeDelta = new Vector3(20f, 0f);
			toggle.targetGraphic = targetGraphic;
			toggle.graphic = image4;
			scrollRect.content = rectTransform5;
			scrollRect.viewport = rectTransform4;
			scrollRect.verticalScrollbar = gameObject6.GetComponent<Scrollbar>();
			scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
			scrollRect.verticalScrollbarSpacing = -3f;
			dropdown.targetGraphic = image;
			dropdown.template = rectTransform3;
			dropdown.captionText = text;
			dropdown.itemText = text2;
			dropdown.AddOptions(new List<string> { "Option A", "Option B", "Option C" });
			dropdown.RefreshShownValue();
			gameObject2.SetActive(value: false);
			return gameObject;
		}

		public static GameObject AddInputField(GameObject obj_parent, Vector2 pos, string field_name)
		{
			GameObject gameObject = new GameObject(field_name);
			gameObject.transform.SetParent(obj_parent.transform);
			gameObject.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector2(160f, 30f);
			Image image = gameObject.AddComponent<Image>();
			image.sprite = sprite_inputFieldBackground;
			image.type = Image.Type.Sliced;
			InputField inputField = gameObject.AddComponent<InputField>();
			inputField.targetGraphic = image;
			GameObject obj = new GameObject("Placeholder");
			obj.transform.SetParent(gameObject.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform2 = obj.AddComponent<RectTransform>();
			rectTransform2.anchorMin = Vector2.zero;
			rectTransform2.anchorMax = Vector2.one;
			rectTransform2.anchoredPosition = new Vector2(0f, -0.5f);
			rectTransform2.sizeDelta = new Vector2(-20f, -13f);
			Text text = obj.AddComponent<Text>();
			text.text = "Enter text...";
			text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			text.fontStyle = FontStyle.Italic;
			float num = 10f / 51f;
			text.color = new Color(num, num, num, 0.5f);
			GameObject obj2 = new GameObject("Text");
			obj2.transform.SetParent(gameObject.transform);
			obj2.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform3 = obj2.AddComponent<RectTransform>();
			rectTransform3.anchorMin = Vector2.zero;
			rectTransform3.anchorMax = Vector2.one;
			rectTransform3.anchoredPosition = new Vector2(0f, -0.5f);
			rectTransform3.sizeDelta = new Vector2(-20f, -13f);
			Text text2 = obj2.AddComponent<Text>();
			text2.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			text2.supportRichText = false;
			text2.color = new Color(num, num, num, 1f);
			inputField.textComponent = text2;
			inputField.placeholder = text;
			return gameObject;
		}

		public static GameObject AddPanel(GameObject obj_parent, string panel_name)
		{
			GameObject obj = new GameObject(panel_name);
			obj.transform.SetParent(obj_parent.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = obj.AddComponent<RectTransform>();
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.sizeDelta = Vector2.zero;
			Image image = obj.AddComponent<Image>();
			image.sprite = sprite_background;
			image.type = Image.Type.Sliced;
			image.color = new Color(1f, 1f, 1f, 0.5f);
			return obj;
		}

		public static GameObject AddScrollView(GameObject obj_parent, Vector2 pos, string view_name)
		{
			GameObject gameObject = new GameObject(view_name);
			gameObject.transform.SetParent(obj_parent.transform);
			gameObject.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
			rectTransform.anchoredPosition = pos;
			rectTransform.sizeDelta = new Vector2(200f, 200f);
			ScrollRect scrollRect = gameObject.AddComponent<ScrollRect>();
			Image image = gameObject.AddComponent<Image>();
			image.sprite = sprite_background;
			image.type = Image.Type.Sliced;
			image.color = new Color(1f, 1f, 1f, 0.5f);
			GameObject gameObject2 = new GameObject("Viewport");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform2 = gameObject2.AddComponent<RectTransform>();
			rectTransform2.anchorMin = Vector2.zero;
			rectTransform2.anchorMax = Vector2.one;
			rectTransform2.pivot = new Vector2(0f, 1f);
			rectTransform2.anchoredPosition = Vector2.zero;
			rectTransform2.sizeDelta = new Vector2(17f, 17f);
			gameObject2.AddComponent<Mask>().showMaskGraphic = false;
			Image image2 = gameObject2.AddComponent<Image>();
			image2.sprite = sprite_UIMask;
			image2.type = Image.Type.Sliced;
			GameObject obj = new GameObject("Content");
			obj.transform.SetParent(gameObject2.transform);
			obj.layer = LayerMask.NameToLayer("UI");
			RectTransform rectTransform3 = obj.AddComponent<RectTransform>();
			rectTransform3.anchorMin = new Vector2(0f, 1f);
			rectTransform3.anchorMax = Vector2.one;
			rectTransform3.pivot = new Vector2(0f, 1f);
			rectTransform3.anchoredPosition = new Vector2(0f, 117f);
			rectTransform3.sizeDelta = new Vector2(0f, 300f);
			GameObject gameObject3 = AddScrollbar(gameObject, Vector2.zero, "Scrollbar Horizontal");
			RectTransform component = gameObject3.GetComponent<RectTransform>();
			component.anchorMin = Vector2.zero;
			component.anchorMax = new Vector2(1f, 0f);
			component.pivot = Vector2.zero;
			component.anchoredPosition = Vector2.zero;
			component.sizeDelta = new Vector2(17f, 20f);
			GameObject gameObject4 = AddScrollbar(gameObject, Vector2.zero, "Scrollbar Vertical");
			RectTransform component2 = gameObject4.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(1f, 0f);
			component2.anchorMax = Vector2.one;
			component2.pivot = Vector2.one;
			component2.anchoredPosition = Vector2.zero;
			component2.sizeDelta = new Vector2(20f, 17f);
			scrollRect.content = rectTransform3;
			scrollRect.viewport = rectTransform2;
			scrollRect.horizontalScrollbar = gameObject3.GetComponent<Scrollbar>();
			scrollRect.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
			scrollRect.horizontalScrollbarSpacing = -3f;
			scrollRect.verticalScrollbar = gameObject4.GetComponent<Scrollbar>();
			scrollRect.verticalScrollbar.direction = Scrollbar.Direction.BottomToTop;
			scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
			scrollRect.verticalScrollbarSpacing = -3f;
			return gameObject;
		}
	}
}
