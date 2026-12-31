using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace KKS_Common
{
	public static class UICreator
	{
		public enum LayoutGroupType
		{
			Grid,
			Horizontal,
			Vertical
		}

		public struct Resources
		{
			public Sprite standard;

			public Sprite background;

			public Sprite inputField;

			public Sprite knob;

			public Sprite checkmark;

			public Sprite radioOn;

			public Sprite radioOff;

			public Sprite dropdown;

			public Sprite fill;

			public Sprite mask;

			public Font font;
		}

		public class DropdownScrollTemplate : MonoBehaviour
		{
			private ScrollRect sr;

			public void Awake()
			{
				sr = base.gameObject.GetComponent<ScrollRect>();
			}

			public void Start()
			{
				Dropdown componentInParent = GetComponentInParent<Dropdown>();
				if (componentInParent != null)
				{
					RectTransform component = base.transform.Find("Viewport").GetComponent<RectTransform>();
					RectTransform component2 = base.transform.Find("Viewport/Content").GetComponent<RectTransform>();
					RectTransform component3 = base.transform.Find("Viewport/Content/Item").GetComponent<RectTransform>();
					float num = component2.rect.height - component.rect.height;
					float value = component3.rect.height * (float)componentInParent.value / num;
					sr.verticalNormalizedPosition = 1f - Mathf.Clamp(value, 0f, 1f);
				}
			}
		}

		private const string kUILayerName = "UI";

		private static Resources s_StandardResources;

		private const float kWidth = 160f;

		private const float kThickHeight = 30f;

		private const float kThinHeight = 20f;

		private static readonly Vector2 s_ThickElementSize = new Vector2(160f, 30f);

		private static readonly Vector2 s_ThinElementSize = new Vector2(160f, 20f);

		private static readonly Vector2 s_ImageElementSize = new Vector2(100f, 100f);

		private static readonly Color s_DefaultSelectableColor = new Color(1f, 1f, 1f, 1f);

		public static readonly Color s_PanelColor = new Color(1f, 1f, 1f, 0.7f);

		public static readonly Color s_TextColor = new Color(0.10980392f, 0.12156863f, 14f / 85f, 1f);

		private static readonly string base64stringStandard = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAACq0lEQVRYCe1XPYgaURCe3dXTKPiDWgWFwIEgJCRICgUDprJLYyV2QqpUBjVFyrRnJQixNZ0I10liUtiJkQSE4E932lhZGPxfzczik3ebXKJ3Lml8MMx7b2e+GWfevv0UfD4f8MNoNMJmswFJkmC9XiuPaC0IAm/2zznvI4oiyLKsYMxms2u+4rXVf1j8LQEv5nOB8hVlhbI5UMiHfAmDsP44hBtakETrd8lk8p7f7wev1wtUxkMGta/T6UCz2YRsNjtF37fYxqy6BeoEzvAMXEaj0Ug8Hge3231IzBtt+/0+FItFKJVKFUzgBRoumLHk8XhAr9crggfvIhaLxTOZDFitVmZzZ01YoVAIxuPxebvdNmM1P9IhJxGoxNvxEMv2rV6vS5QQlXC1WimavQ3McF9NbSPR6XSKns/nEAgEZHxDHiHGD8IRCXwriVQqpQSnwNQrlsC+AdV27EcwLIPBAHiuJEwqwZLjT1YkGAwCZblY7Fqkxrz1mjAJm2LgiDAgHXfBPHA6ncqFwR4eW9NlZLPZ6KK7z7B1bIL6jEuG2z7ulG5ajLM74XwLjhtpT7RTAqcKnCpwqsCpAnwFFsvlcs8L9PZm0ymxM/jJEPgErobDIdvXTG9jXLEAfAIVZENsXzPdaDToc/yJ/jeQ/EbJarUaMRZNEqAWh8NhGfGfYIAWBRFZJqhb+J3O53I5TYITaD6fJ5VDqtZiVFCy2+0K9yP+h/K52+0+HY1G58SWLRYLOdx5DAYDKBQKUC6XK0jLEsiMaCjsS3K5XHwAGanyB6TOY+Twz8xms56IpMPh4G32nvd6PahWq5BOp6eI+QYdXymROQT1HxMwmUzssRfL9BIXz1Ees80D9Xe0/4I9f4+6Q76TyYTUbvCccLe5nZDDa/XmsdfaHPcDsvwFBzQ1BoCREl8AAAAASUVORK5CYII=";

		private static readonly string base64stringBackground = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAACcUlEQVRYCe1XP2gaYRR/d6eHtUJ1EJGCUghEhIpL1w7F4ZwyiiA6CJkChWTp0LGbpFOhECiIKC4undRqs7pkCMbBLILZHFxMNBo87XvHffLlqG2tXrvcg8f7vnfvn+99d/4+IRwOA08OhwOWyyVIkgSLxUJ7RHtBEHiz3655H1EUQVVVLcZ0On3kKz7a/YfNrwrYx3pOkS+Q58jLDZl8yJdiUKyfkrBmBMdo/SGVSj0JhUIQDAaB2rgJ0fj6/T50u10oFov36Psex/jROAJjATKega+xWEyJx+Pg8/k2ybnWdjAYQLVahWazWcMCDtDwgRlLgUAA7Ha7xnjwThVFSWUyGXC5XMxma0mxotEojMfjPezKU+zmNzrkxHxfX2Kmo2QyuXXCdQESiQS9YW/x+erVE2lWOmfT6bRks9nW+W+tl2UZ8FxJ2IEsnSmNuahKJBLhtuYs9RwKi27jPjAvvF4v05smPR4PjeE5S8D3Wzaz/Syh0+mkL+IztucPIdP9U2kVYHXA6oDVAasDfAce5nOCceaSDsnuWBa+gJvhcMj0pkk9xw1LwBdQa7fbTG+a7HQ69HfcoHsDsUh4QOezfD6vssuIGRXQiAuFgopI6MsKEbFKUF5hIZ9LpZIZubWY5XKZ5Cf8kVcMCkqEUKgynb8jan01Go32/H7/zpAxwfJKpQKNRqM2m82yeE0j0q5rkgGGqQiVS71e77Zer79G9GInIOl2u/+qK3QxabVakMvl7jHmOwxypGXmohkvJkCQSad9bNMhrt8gR5lyQ3mJ9uc47zOU1+Q7mUxIrIjHhCulviCHE6Ny13v+Ndx17D+K9wOIMPdcvW69BQAAAABJRU5ErkJggg==";

		private static readonly string base64stringInputField = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAADAElEQVRYCe1XTWhaQRAeff7EhBCECCEetFAQAi1tpKCXQnoI5tRrDh6EYk+FQHsppcdCoVAPUiz03iDeelIsba4hCC0IosdEBL0I0hKj0dj5FvexPpNW0yftwYV5O29355tvZ3Z58ywbGxuktoWFBRoMBqRpGl1cXIgpvFssFnXZH3XVxmq1Ur/fFxhnZ2cjttaRt3/w8jsCAebzlqXA0mMZTCmwgS0wgHVps1yRgqe8+tXu7q4rEAiQz+cTKbkU4YpBhPz4+JgqlQql0+k2L3vJaUwYU2Ak4OAz8Glrayuys7NDXq9XOEYOr3MGcIZApFarUTabpYODgxwTeMhkupK3zeVySR2H7s329nYkFouR0+kkh8NBNptNJ6EvnECRznu9HuFgx+NxstvtkXw+/5rnnkkISzAYlPotnvi2v7+vLS8vCyOQwG342wh0Oh1C6FutFkWj0T7fkNvstATH2tramrh2PPiCdx7e3NykpaUlWlxcFBFg1iIKMhIgNK0AA5sABou1WCx2OKV5pFW9BZFwOCycIy3S8XV2j50J8KFTYAETG4MPbhE80GzK4bqB046wgykcm9Xk7oG9vr6OiHsltk0q3DsQdrOdS3xJwu12Izor+rhU0M/KufQBEjg/ahuJs5IOdY2pujG1YwRmSQLYRvwRAqZudUKwOYF5BOYR+K8i0D0/P5/w9l5/WbuN6ox+SgQ1AieNRkOOz6yv1+vAPpEOVAK5w8NDOT6z/ujoCJ/jzyyiEBoryQqFgmb8YJjFptvtUigU6jP+XcYsAtcqmXBf5A/F+0QiYZa/MZxkMomxd1x7FlG0QjQUCKhch/KlXC7fazabN/1+P62s6HXDGNg0A9VqlVKpFGUymRwXqI+4VEcTJbvm8XhUrD4XDB9LpdIP/pm4zzWcHWXU6uqqumZiHT8luVyO9vb22oz5nA2fCM8KgvHHRFTDw/kAh+gx6w9Y7ig206jfefFXzvkH7iswPD09Rac3tSbUB4cKDPQfCOOkWe/qNTQLcyqcXwq3JfQyc9i3AAAAAElFTkSuQmCC";

		private static readonly string base64stringKnob = "iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAYAAACqaXHeAAAF40lEQVR4Ae1b20ujRxSfXLzB4iVUvBR98IKoRQNi1BooCoHAanGlgg8FfXGlUO1iaaF/gPiwWFZZLMEXfSgIhq6tLC3I4hXFFUVEC+IV31RQi4p37fkN+dooCmZmEo18BybzZeY71znnZL4zXwxVVVVMBayurnIyKSkpbHl5mRmNRnZ1dcXH0IeFhbGzszM+hu8Gg+G/ee0aPVpISAg7OTnh1yCAscvLS5aWlsYWFhZYREQEAx8VYFRBJJhp6AYI5tVTIbvuASqsGMw0dA8I5tVTIbvuASqsGMw0dA8I5tVTIbvuASqsGMw0zAEU3kK8nNS+oGalZvL01LFZaheefpj6v6jtUPM7BMIAL0iLb8LDwx2lpaUsLy+PZWRk8Mdl9IDFxcU8PO5Sb5uenn45Pj6Ox+EBmvqF2jvc4y/wpwFsJPSbkpKSItQcCgoK7tQhMzOTz2VnZ7PKykp+PTk56ejt7XUMDg5O0MArah/5hOIPfxgArt2alZX1HRQvLy8XEhkGQ+vv7y8iQ0zOz8+3EaHvqSFUlIEJVlcBu7u7IBO1s7PzW3V19dctLS1MW1lMoAp0cXHBzs/PeWUI/enpKb/WxhEGWrUIVSAAwqSsrIwdHBwUjo6O2gjvd6oYncbExPB52Q+VBogi4cdra2uLmpqamMkER6DlIqVRCoOyuNaUhKIa4BoNc97GgBFQWgOt4uJidnx8nEYlsQoa/5UMcKLhy/SqDGDCykP5hoYGLg+UQV0PK+2t7H2FBQ6MgQYjwBiFhYUwZOzs7KzVYrH0EK3/rXhfwjfuM2vFzBvjPn0lZVvJ7Z2a8lhtKK4CYEhaeWY2m1loaCgDj6OjI2dPT08rGQbJUQpMiYmJUgQI2W61Wl3Nzc18pTRXlyV6Ex+GQIMhbDYbo5/Lws3NzQ9038bNe335btTiT7QnoVqQ7SEYXB4u6y8Abc0bwBO8ReXW8GSfBV7Q5sbudDp5ksMK+RvAA14GnuBN/LDREgYjkotoI64/YCX85fZ3aQVPAE/whgyi8gNPxgOS4+Pji/Lz85UlvLsUvm0cSRa8IQPNJ992z33GZHLAc7vdzlfiPoz8cQ+8ADJQPD/XYtrXXsYA9tzcXJ6Z/aHcfWgiH0AGUtruq+La/WbEgSBkJSUlCaKqQ4MMpEOWKEUzLCEIybGxsYKo6tAgA+kgnANkPOAZjqkfGiADecAzUTlkfgVEeT4qPJkQOKA9uQUvMzwkkAwIgQNRGWRCYIP24pbIyEhR3krwSAaEgPDzgEwILG5sCPNVojyIrK+vwwP+RjIXaTIGGKbncmWKiBKam5uDB4xRQ+9zkwmB9xMTqFc+LEAGUvy9qBQyO0HkgImpqSlR3tJ44A0ZyPU3RNwfODIhAAVe9/X1SSsiSsDD+7UoPvBkPABJ593w8PDYwADOMAIL4DkyMoIYlDo4obKakZeyJPqfsBKBKIZoJgYv8KTY/1Ek8XnjmBISEjS6oj1ywSf7+/s2VG0DAW1tbWxoaOgt8XLJ8jOnpqbK0gD+K7fbnUH7ckd9fb0KenfScLlcjHgN0Guz0hVhMDHgsFIRRJFrTtbU1GTU1dUpInmdTGdnJ+vu7l6kcMVB4z/XZ8W+mRXu5SHQ5yRgz+HhoaOxsZHnFjGxrmMh5tvb2/nK00vX1TSrRHlwMXgKi9c5yn0zraysvMnJyfm2oqKCORwOKWrI9kh4tON7S+EKt1dad1d1NOat5NXe3t6fW1tbHyhRfba2tvZpdHQ08zXZzszMsI6ODtbV1fVxe3u7mjK3i84Dhas33gJ6X/vDA5h23OY5JPmKYrYpLi6uCAVMvPOfnp7OwwM9YGlpif+Mosd/DcbGxvgOj1z/Z5p2awetqv4jwJl6PvzxfoA3fVy7afXc5BHJlL2/pGsrjaHd+ooMba5myWB/0H0BedQMhAFgBAAUwm/3owLZZ4FHpYyIMLoBRKz2lHB0D3hKqymii+4BIlZ7Sji6Bzyl1RTRRfcAEas9JRzdA57Saoro8i/AdSKS82NklAAAAABJRU5ErkJggg==";

		private static readonly string base64stringCheckmark = "iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAYAAACqaXHeAAACtElEQVR4Ae1aPW8TQRC981n++gd2Q+OWwhYUpMpPoEIuQmdR0aKUHKKgDUpS5g8k4Q9QmYbWpMUd0LlyE9mRz+aNvRuOS0Ru0c2edzUnnfbjZmfnvXk3trMJ+/1+YPuaz+e5tmw2m8FqtQoqlUqwXq9zrTE1qpgu8M1eCPAto6Z4RAGmjPlmLwrwLaOmeEQBpoz5Zi8K8C2jpnhEAaaM+WYvCvAto6Z4RAGmjPlmLwrwLaOmeEQBpoz5Zi8KcCSjQ8T5liPWKofTgn0+w5nAKXzWlN93Rfrf9VegHYbhZQr8oyLBk69dVkANmSfwHQX6CmS8Vv3CmlIIaDQawX3HY5mjsGOg3COkIGKWJMkLdK9pXORVCgE5AAxh80rZAf96iPPB7znWGZvsIgG66G3AAPxHVQeMweVZwEmA/tgyqdrZovd1sVgc5gHyvzZcBBD4OBVUHhKyRW8K2Q9ardZNyk/h3SokVrhTOIRqQ+03Vp07JNTr9c0jOv/H/wGcYKCLXoL1LzH3U61la6J2u83hfASnRMK+cq7bL2ocLJfLoFrdChB2Q8zH+hna97jPUmO27jYCHvcxqQvgdC2I1TZZJWSL3udut0sEWLk4CSAAD5HQAUHpb3q/QNrBZDJJrKDHJtwE/IuEDwB/AYOOAnuD8SCKoqkaW2m4akA2+BEmgO9PTQDQ5xg/0YbI/Bvc5/Ta2LxtKEBj/Ot1APjH+gHaT+Px+Cg1ttYNe72etc3URjHA68JIUxOMn6KdqedWG5sK0MBulQCpX+Oznn7klAKeAiqDANp3QwLaH/gS9I0myrrKIoDwxmWBTu+7638RSsfK0hcCWGh1yKkowKFksYQqCmCh1SGnogCHksUSqiiAhVaHnIoCHEoWS6iiABZaHXIqCnAoWSyhigJYaHXIqSjAoWSxhPob1NX3+1sIAzwAAAAASUVORK5CYII=";

		private static readonly string base64stringDropdown = "iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAYAAACqaXHeAAABf0lEQVR4Ae1XW5LDIAxLd3uJXCMnyM1Kb8aeLGt1Qifr6YNNivmQmPGACWBLyEl7mqZpYG5fzOCBXQRIAeQMqATIBaCXoEpAJUDOgEqAXAD6CqgEVALkDKgEyAWgr4BKQCVAzoBKgFwA+gqoBBqXwMXOh+1tR/e/jXt+u2L/AiSfNtuvm3HN8Oj+mhjDeVmWqoU7Fp2slW1pHdSS8Ae85Xg/qBz4qf57HMdPneXPyTYBEub1Qel/Vv9Z58GDtPRs8dH5lgQgt2z2HxJCwSPB1gQgRjarISEcPJKLIABxstkrErqAR2JRBCBWNntEwmzzyezW7IXXtOZLnNJHEoCY2cyTMNvcrUWDR9BoAhAzm21JwNzQAzzi9iAAcbPZnYRe4JFIy1+COP9VSwa8PE9lEN33JABYUzRgH0//Bj0jbL4UwHbjHq8U4Blh86UAthv3eKUAzwibLwWw3bjHKwV4Rth8KYDtxj1eKcAzwuZLAWw37vFKAZ4RNl8KYLtxj/cXjVJGhgLwVAYAAAAASUVORK5CYII=";

		private static readonly string base64stringMask = "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAA1UlEQVRYCe1Wyw7CMAxjPA78/8dyQFBiiRw6O7SwVjuQSFG1xbXdtIcspZTDnnHcUxzaaeDcuIKL1ZGnBi4qP6xwf6fELMEjxNVcLUdd0dO4bpZYq4gERopD0A9UiXth/RMtj4ytsd98gxPcVSghAlU7tn0QtzLw64PrsUbcykAP0TBMGsgOZAeyA9mBv+sAjeCqAxijZkXXRIQZblYQt+oAQOR0gCNwdhmAlhwgN5iAODgpoqnYgRihkDTJOODDigfnp6aT+76WAcdNW9UbmCamiNPAC3RjIzMoafZvAAAAAElFTkSuQmCC";

		private static readonly string base64stringRadioOn = "iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAQAAAAAYLlVAAACF0lEQVR4nOyXz0obQRyAc9s8QvIQeZC9+a9WjdGoqTVWEwWNgrUUXEEJVvDg7sVCBT0Vj6KCwoqHFQmoeFov4j6Bs65QSvk5O5NQEDSzM7PmMnwP8H3Mzs78JgGJ1tJivQpQASpABagAFaACeAO0J/3a2rM33UV/0d90f9tX1pMO2vsEpG/Mb2gaQqYI5Tpf0aUJ6XgDkvfGQvBSXCJMEuaCOwOScQWkdp3XxJQJzBfYdiAVR0Cm6r0t/s+y9y8jOyBV9ZqLxwlFzLLHugps+uSOwyYuwlidnw7bXmAKuDPYxZ8Jo5hbQ1ZAuhJEEYd8wpQDlp+SIaBmRhM3KIBjygjQ5lFUcQFGCFOo+enYNCDQo4tDhgmPunDAhcUjHoYhwpklHLBj84jzdbZs4YCqyyMeJAzAkiscMO3ziCk5KPoSAnjElH4YEw9YcXnElCx8F/8Ev2wecQNLfBOeWTziPkIvnIj/ho86j5jSA0j8IAJtAkUXh3yEgoyjGBKnZlQxpRuOpVxG+DoeDaKJKXlZ1zEkro0o4m74QKhJG0jwSLbhsIu7CFWZIxkmNeuxiUM6oSR5KMX8zcx4zcWUkvdH+lhOVmHNeVvcQViN6WESkqwZg8Fr4nZMNjiP8WlGSR+ZefRS3A5tkEMHsT9OG2hIP7TW7Yqb8/v9ivvD3rce3u15LhkVoAJUgApQASpABbQ84BkAAP//AwD72Cgo9RMxtAAAAABJRU5ErkJggg==";

		private static readonly string base64stringRadioOff = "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";

		private static readonly string base64stringFill = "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";

		public static Resources GetStandardResources
		{
			get
			{
				if (s_StandardResources.standard == null)
				{
					s_StandardResources.standard = CreateSprite(base64stringStandard, border: true);
					s_StandardResources.mask = CreateSprite(base64stringMask, border: true);
					s_StandardResources.background = CreateSprite(base64stringBackground, border: true);
					s_StandardResources.inputField = CreateSprite(base64stringInputField, border: true);
					s_StandardResources.knob = CreateSprite(base64stringKnob);
					s_StandardResources.checkmark = CreateSprite(base64stringCheckmark);
					s_StandardResources.radioOn = CreateSprite(base64stringRadioOn);
					s_StandardResources.radioOff = CreateSprite(base64stringRadioOff);
					s_StandardResources.dropdown = CreateSprite(base64stringDropdown);
					s_StandardResources.fill = CreateSprite(base64stringFill);
					s_StandardResources.font = Utl.DefaultFont;
				}
				return s_StandardResources;
			}
		}

		private static Sprite CreateSprite(string base64string, bool border = false)
		{
			Texture2D texture2D = new Texture2D(0, 0);
			texture2D.LoadImage(Convert.FromBase64String(base64string));
			return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), 200f, 0u, SpriteMeshType.FullRect, border ? new Vector4(10f, 10f, 10f, 10f) : new Vector4(0f, 0f, 0f, 0f));
		}

		private static Sprite ImageSprite(string path)
		{
			GameObject gameObject = GameObject.Find(path);
			if ((bool)gameObject)
			{
				Image component = gameObject.GetComponent<Image>();
				if ((bool)component)
				{
					return component.sprite;
				}
			}
			return null;
		}

		private static GameObject CreateUIElementRoot(string name, Vector2 size)
		{
			GameObject gameObject = new GameObject(name);
			gameObject.AddComponent<RectTransform>().sizeDelta = size;
			return gameObject;
		}

		public static GameObject CreateUIObject(string name, GameObject parent)
		{
			GameObject gameObject = new GameObject(name);
			gameObject.AddComponent<RectTransform>();
			SetParentAndAlign(gameObject, parent);
			return gameObject;
		}

		private static void SetDefaultTextValues(Text lbl)
		{
			lbl.color = s_TextColor;
		}

		public static void SetDefaultColorTransitionValues(Selectable slider)
		{
			ColorBlock colors = slider.colors;
			colors.highlightedColor = new Color(0.882f, 0.882f, 0.882f);
			colors.pressedColor = new Color(0.698f, 0.698f, 0.698f);
			colors.disabledColor = new Color(0.521f, 0.521f, 0.521f);
		}

		private static void SetParentAndAlign(GameObject child, GameObject parent)
		{
			if (!(parent == null))
			{
				child.transform.SetParent(parent.transform, worldPositionStays: false);
				SetLayerRecursively(child, parent.layer);
			}
		}

		private static void SetLayerRecursively(GameObject go, int layer)
		{
			go.layer = layer;
			Transform transform = go.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				SetLayerRecursively(transform.GetChild(i).gameObject, layer);
			}
		}

		public static EventSystem CreateEventSystem(GameObject parent = null, string name = "EventSystem")
		{
			EventSystem eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
			if (eventSystem == null)
			{
				GameObject gameObject = new GameObject(name);
				SetParentAndAlign(gameObject, parent);
				eventSystem = gameObject.AddComponent<EventSystem>();
				gameObject.AddComponent<StandaloneInputModule>();
			}
			return eventSystem;
		}

		public static void CenterBottomPosition(RectTransform rect, Vector2Int pos)
		{
			CenterBottomPosition(rect, pos.x, pos.y);
		}

		public static void CenterBottomPosition(RectTransform rect, int x = 0, int y = 0)
		{
			if (!(null == rect))
			{
				RectTransform rectTransform = rect.ParentRectTransform();
				if (!(null == rectTransform))
				{
					rect.localPosition = new Vector2((float)x + rect.rect.width / 2f - rectTransform.rect.width / 2f, (float)(-y) + rect.rect.height / 2f + rectTransform.rect.height / 2f);
				}
			}
		}

		public static void LeftTopPosition(RectTransform rect, Vector2Int pos)
		{
			LeftTopPosition(rect, null, pos.x, pos.y);
		}

		public static void LeftTopPosition(RectTransform rect, int x = 0, int y = 0)
		{
			LeftTopPosition(rect, null, x, y);
		}

		public static void LeftTopPosition(RectTransform rect, RectTransform parentRT, int x = 0, int y = 0)
		{
			if (!(null == rect))
			{
				if (null == parentRT)
				{
					parentRT = rect.ParentRectTransform();
				}
				if (!(null == parentRT))
				{
					rect.localPosition = new Vector2(x, -y) + rect.rect.min * new Vector2(-1f, 1f) + parentRT.rect.min * new Vector2(1f, -1f);
				}
			}
		}

		public static void LeftBottomPosition(RectTransform rect, Vector2Int pos)
		{
			LeftBottomPosition(rect, pos.x, pos.y);
		}

		public static void LeftBottomPosition(RectTransform rect, int x = 0, int y = 0)
		{
			if (!(null == rect))
			{
				RectTransform rectTransform = rect.ParentRectTransform();
				if (!(null == rectTransform))
				{
					Utl.LogOutput($"LeftBottomPosition: rect({rect.rect}, parentRT({rectTransform.rect}), x = {x}, y = {y})");
					rect.localPosition = new Vector2((float)x - rect.rect.x + rectTransform.rect.x, (float)(-y) + rect.rect.height - rectTransform.rect.y);
				}
			}
		}

		public static void RightTopPosition(RectTransform rect, int x = 0, int y = 0)
		{
			RectTransform rectTransform = rect.ParentRectTransform();
			if (!(null == rectTransform))
			{
				rect.localPosition = new Vector2((float)(-x) - rect.rect.width / 2f + rectTransform.rect.width / 2f, (float)(-y) - rect.rect.height / 2f + rectTransform.rect.height / 2f);
			}
		}

		public static Image CreateInsidePanel(GameObject parentObj, Vector2Int pos, string name = "InsidePanel")
		{
			RectTransform component = parentObj.GetComponent<RectTransform>();
			Image image = CreateUIObject(name, parentObj).AddComponent<Image>();
			image.sprite = GetStandardResources.background;
			image.type = Image.Type.Sliced;
			image.color = s_PanelColor;
			Vector2 vector = Vector2.one * 10f * 2f;
			image.rectTransform.sizeDelta = component.sizeDelta - vector - (pos - vector / 2f);
			LeftTopPosition(image.rectTransform, pos);
			return image;
		}

		public static Image CreatePanel(GameObject parent = null, string name = "Panel")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThickElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.one;
			component.anchoredPosition = Vector2.zero;
			component.sizeDelta = Vector2.zero;
			Image image = gameObject.AddComponent<Image>();
			image.sprite = GetStandardResources.background;
			image.type = Image.Type.Sliced;
			image.color = s_PanelColor;
			return image;
		}

		public static void SetImageSelectable(Image image)
		{
			image.sprite = GetStandardResources.standard;
			image.color = new Color(s_DefaultSelectableColor.r, s_DefaultSelectableColor.g, s_DefaultSelectableColor.b, 0.8f);
		}

		public static Button CreateButton(GameObject parent, string name, float width)
		{
			return CreateButton(parent, name, name, width);
		}

		public static Button CreateButton(GameObject parent = null, string name = "Button", string defaultLabel = "", float width = 0f)
		{
			if (string.IsNullOrEmpty(defaultLabel))
			{
				defaultLabel = name;
			}
			width = ((0f < width) ? width : (s_ThickElementSize.x * 1f / 2f));
			GameObject gameObject = CreateUIElementRoot(name, new Vector2(width, s_ThickElementSize.y));
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = new GameObject("Text");
			SetParentAndAlign(gameObject2, gameObject);
			Image image = gameObject.AddComponent<Image>();
			image.sprite = GetStandardResources.standard;
			image.type = Image.Type.Sliced;
			image.color = s_DefaultSelectableColor;
			Button button = gameObject.AddComponent<Button>();
			SetDefaultColorTransitionValues(button);
			ColorBlock colors = button.colors;
			colors.selectedColor = new Color(0.7019608f, 0.8980392f, 84f / 85f);
			button.colors = colors;
			Text text = gameObject2.AddComponent<Text>();
			text.text = defaultLabel;
			text.font = GetStandardResources.font;
			text.alignment = TextAnchor.MiddleCenter;
			SetDefaultTextValues(text);
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.one;
			component.sizeDelta = Vector2.zero;
			return button;
		}

		public static Text CreateText(GameObject parent = null, string name = "Text", string defaultLabel = "Text")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThickElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			Text text = gameObject.AddComponent<Text>();
			text.text = defaultLabel;
			text.font = GetStandardResources.font;
			SetDefaultTextValues(text);
			return text;
		}

		public static Image CreateImage(GameObject parent = null, string name = "Image")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ImageElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			return gameObject.AddComponent<Image>();
		}

		public static RawImage CreateRawImage(GameObject parent = null, string name = "RawImage")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ImageElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			return gameObject.AddComponent<RawImage>();
		}

		public static Slider CreateSlider(GameObject parent = null, string name = "Slider")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThinElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Background", gameObject);
			GameObject gameObject3 = CreateUIObject("Fill Area", gameObject);
			GameObject gameObject4 = CreateUIObject("Fill", gameObject3);
			GameObject gameObject5 = CreateUIObject("Handle Slide Area", gameObject);
			GameObject gameObject6 = CreateUIObject("Handle", gameObject5);
			Image image = gameObject2.AddComponent<Image>();
			image.sprite = GetStandardResources.background;
			image.type = Image.Type.Sliced;
			image.color = s_DefaultSelectableColor;
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 0.25f);
			component.anchorMax = new Vector2(1f, 0.75f);
			component.sizeDelta = new Vector2(0f, 0f);
			RectTransform component2 = gameObject3.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0f, 0.25f);
			component2.anchorMax = new Vector2(1f, 0.75f);
			component2.anchoredPosition = new Vector2(-5f, 0f);
			component2.sizeDelta = new Vector2(-20f, 0f);
			Image image2 = gameObject4.AddComponent<Image>();
			image2.sprite = GetStandardResources.standard;
			image2.type = Image.Type.Sliced;
			image2.color = s_DefaultSelectableColor;
			gameObject4.GetComponent<RectTransform>().sizeDelta = new Vector2(10f, 0f);
			RectTransform component3 = gameObject5.GetComponent<RectTransform>();
			component3.sizeDelta = new Vector2(-20f, 0f);
			component3.anchorMin = new Vector2(0f, 0f);
			component3.anchorMax = new Vector2(1f, 1f);
			Image image3 = gameObject6.AddComponent<Image>();
			image3.sprite = GetStandardResources.knob;
			image3.color = s_DefaultSelectableColor;
			gameObject6.GetComponent<RectTransform>().sizeDelta = new Vector2(20f, 0f);
			Slider slider = gameObject.AddComponent<Slider>();
			slider.fillRect = gameObject4.GetComponent<RectTransform>();
			slider.handleRect = gameObject6.GetComponent<RectTransform>();
			slider.targetGraphic = image3;
			slider.direction = Slider.Direction.LeftToRight;
			SetDefaultColorTransitionValues(slider);
			return slider;
		}

		public static Scrollbar CreateScrollbar(GameObject parent = null, string name = "Scrollbar")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThinElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Sliding Area", gameObject);
			GameObject gameObject3 = CreateUIObject("Handle", gameObject2);
			Image image = gameObject.AddComponent<Image>();
			image.sprite = GetStandardResources.background;
			image.type = Image.Type.Sliced;
			image.color = s_DefaultSelectableColor;
			Image image2 = gameObject3.AddComponent<Image>();
			image2.sprite = GetStandardResources.standard;
			image2.type = Image.Type.Sliced;
			image2.color = s_DefaultSelectableColor;
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			component.sizeDelta = new Vector2(-20f, -20f);
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.one;
			RectTransform component2 = gameObject3.GetComponent<RectTransform>();
			component2.sizeDelta = new Vector2(20f, 20f);
			Scrollbar scrollbar = gameObject.AddComponent<Scrollbar>();
			scrollbar.handleRect = component2;
			scrollbar.targetGraphic = image2;
			SetDefaultColorTransitionValues(scrollbar);
			return scrollbar;
		}

		public static Toggle CreateCheckbox(GameObject parent = null, string name = "Checkbox", string defaultLabel = "Checkbox", bool isOn = true)
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThinElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Background", gameObject);
			GameObject gameObject3 = CreateUIObject("Checkmark", gameObject2);
			GameObject gameObject4 = CreateUIObject("Label", gameObject);
			Toggle toggle = gameObject.AddComponent<Toggle>();
			toggle.isOn = isOn;
			Image image = gameObject2.AddComponent<Image>();
			image.sprite = GetStandardResources.standard;
			image.type = Image.Type.Sliced;
			image.color = s_DefaultSelectableColor;
			Image image2 = gameObject3.AddComponent<Image>();
			image2.sprite = GetStandardResources.checkmark;
			Text text = gameObject4.AddComponent<Text>();
			text.text = defaultLabel;
			text.font = GetStandardResources.font;
			SetDefaultTextValues(text);
			toggle.graphic = image2;
			toggle.targetGraphic = image;
			SetDefaultColorTransitionValues(toggle);
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(0f, 1f);
			component.anchoredPosition = new Vector2(10f, -10f);
			component.sizeDelta = new Vector2(20f, 20f);
			RectTransform component2 = gameObject3.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0.5f, 0.5f);
			component2.anchorMax = new Vector2(0.5f, 0.5f);
			component2.anchoredPosition = Vector2.zero;
			component2.sizeDelta = new Vector2(20f, 20f);
			RectTransform component3 = gameObject4.GetComponent<RectTransform>();
			component3.anchorMin = new Vector2(0f, 0f);
			component3.anchorMax = new Vector2(1f, 1f);
			component3.offsetMin = new Vector2(23f, 1f);
			component3.offsetMax = new Vector2(-5f, -2f);
			component3.localPosition += Vector3.down * 1f;
			return toggle;
		}

		public static Toggle CreateRadioButton(GameObject parent = null, string name = "RadioButton", string defaultLabel = "RadioButton", bool isOn = true)
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThinElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Background", gameObject);
			GameObject gameObject3 = CreateUIObject("Checkmark", gameObject2);
			GameObject gameObject4 = CreateUIObject("Label", gameObject);
			Toggle toggle = gameObject.AddComponent<Toggle>();
			toggle.isOn = isOn;
			Image image = gameObject2.AddComponent<Image>();
			image.sprite = GetStandardResources.radioOff;
			image.type = Image.Type.Sliced;
			image.color = s_DefaultSelectableColor;
			Image image2 = gameObject3.AddComponent<Image>();
			image2.sprite = GetStandardResources.radioOn;
			Text text = gameObject4.AddComponent<Text>();
			text.text = defaultLabel;
			text.font = GetStandardResources.font;
			SetDefaultTextValues(text);
			toggle.graphic = image2;
			toggle.targetGraphic = image;
			SetDefaultColorTransitionValues(toggle);
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(0f, 1f);
			component.anchoredPosition = new Vector2(10f, -10f);
			component.sizeDelta = new Vector2(20f, 20f);
			RectTransform component2 = gameObject3.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0.5f, 0.5f);
			component2.anchorMax = new Vector2(0.5f, 0.5f);
			component2.anchoredPosition = Vector2.zero;
			component2.sizeDelta = new Vector2(20f, 20f);
			RectTransform component3 = gameObject4.GetComponent<RectTransform>();
			component3.anchorMin = new Vector2(0f, 0f);
			component3.anchorMax = new Vector2(1f, 1f);
			component3.offsetMin = new Vector2(23f, 1f);
			component3.offsetMax = new Vector2(-5f, -2f);
			component3.localPosition += Vector3.down * 1f;
			return toggle;
		}

		public static Toggle CreateToggleButton(GameObject parent, string name = "Toggle", string defaultLabel = "", bool isOn = true)
		{
			return CreateToggleButton(parent, 0f, name, defaultLabel, isOn);
		}

		public static Toggle CreateToggleButton(GameObject parent, float width = 0f, string name = "Toggle", string defaultLabel = "", bool isOn = true)
		{
			GameObject gameObject = CreateUIElementRoot(name, new Vector2((0f == width) ? (s_ThickElementSize.x * 3f / 4f) : width, s_ThickElementSize.y));
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Background", gameObject);
			GameObject gameObject3 = CreateUIObject("Checkmark", gameObject2);
			GameObject gameObject4 = CreateUIObject("Label", gameObject);
			Toggle toggle = gameObject.AddComponent<Toggle>();
			toggle.isOn = isOn;
			Image image = gameObject2.AddComponent<Image>();
			image.sprite = GetStandardResources.standard;
			image.type = Image.Type.Sliced;
			image.color = s_PanelColor;
			Image image2 = gameObject3.AddComponent<Image>();
			image2.sprite = GetStandardResources.standard;
			image2.type = Image.Type.Sliced;
			image2.color = s_DefaultSelectableColor;
			Text text = gameObject4.AddComponent<Text>();
			text.text = (string.IsNullOrEmpty(defaultLabel) ? name : defaultLabel);
			text.font = GetStandardResources.font;
			text.alignment = TextAnchor.MiddleCenter;
			SetDefaultTextValues(text);
			toggle.graphic = image2;
			toggle.targetGraphic = image;
			SetDefaultColorTransitionValues(toggle);
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			component.sizeDelta = gameObject.GetComponent<RectTransform>().sizeDelta;
			gameObject3.GetComponent<RectTransform>().sizeDelta = component.sizeDelta;
			gameObject4.GetComponent<RectTransform>().sizeDelta = component.sizeDelta;
			return toggle;
		}

		public static InputField CreateInputField(GameObject parent = null, string name = "InputField", string defaultPlaceholder = "Enter text...")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThickElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Placeholder", gameObject);
			GameObject gameObject3 = CreateUIObject("Text", gameObject);
			Image image = gameObject.AddComponent<Image>();
			image.sprite = GetStandardResources.inputField;
			image.type = Image.Type.Sliced;
			image.color = s_DefaultSelectableColor;
			InputField inputField = gameObject.AddComponent<InputField>();
			SetDefaultColorTransitionValues(inputField);
			Text text = gameObject3.AddComponent<Text>();
			text.text = "";
			text.font = GetStandardResources.font;
			text.supportRichText = false;
			SetDefaultTextValues(text);
			Text text2 = gameObject2.AddComponent<Text>();
			text2.text = defaultPlaceholder;
			text2.font = GetStandardResources.font;
			text2.fontStyle = FontStyle.Italic;
			Color color = text.color;
			color.a *= 0.5f;
			text2.color = color;
			RectTransform component = gameObject3.GetComponent<RectTransform>();
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.one;
			component.sizeDelta = Vector2.zero;
			component.offsetMin = new Vector2(10f, 6f);
			component.offsetMax = new Vector2(-10f, -7f);
			RectTransform component2 = gameObject2.GetComponent<RectTransform>();
			component2.anchorMin = Vector2.zero;
			component2.anchorMax = Vector2.one;
			component2.sizeDelta = Vector2.zero;
			component2.offsetMin = new Vector2(10f, 6f);
			component2.offsetMax = new Vector2(-10f, -7f);
			inputField.textComponent = text;
			inputField.placeholder = text2;
			return inputField;
		}

		public static Dropdown CreateDropdown(GameObject parent = null, string name = "Dropdown", string defaultLabel = "Option A")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThickElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Label", gameObject);
			GameObject gameObject3 = CreateUIObject("Arrow", gameObject);
			GameObject gameObject4 = CreateUIObject("Template", gameObject);
			GameObject gameObject5 = CreateUIObject("Viewport", gameObject4);
			GameObject gameObject6 = CreateUIObject("Content", gameObject5);
			GameObject gameObject7 = CreateUIObject("Item", gameObject6);
			GameObject gameObject8 = CreateUIObject("Item Background", gameObject7);
			GameObject gameObject9 = CreateUIObject("Item Checkmark", gameObject7);
			GameObject gameObject10 = CreateUIObject("Item Label", gameObject7);
			GameObject gameObject11 = CreateScrollbar().gameObject;
			gameObject11.name = "Scrollbar";
			SetParentAndAlign(gameObject11, gameObject4);
			Scrollbar component = gameObject11.GetComponent<Scrollbar>();
			component.SetDirection(Scrollbar.Direction.BottomToTop, includeRectLayouts: true);
			RectTransform component2 = gameObject11.GetComponent<RectTransform>();
			component2.anchorMin = Vector2.right;
			component2.anchorMax = Vector2.one;
			component2.pivot = Vector2.one;
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, 0f);
			Text text = gameObject10.AddComponent<Text>();
			SetDefaultTextValues(text);
			text.font = GetStandardResources.font;
			text.alignment = TextAnchor.MiddleLeft;
			Image image = gameObject8.AddComponent<Image>();
			image.color = new Color32(245, 245, 245, byte.MaxValue);
			Image image2 = gameObject9.AddComponent<Image>();
			image2.sprite = GetStandardResources.checkmark;
			Toggle toggle = gameObject7.AddComponent<Toggle>();
			toggle.targetGraphic = image;
			toggle.graphic = image2;
			toggle.isOn = true;
			gameObject5.AddComponent<Mask>().showMaskGraphic = false;
			Image image3 = gameObject5.AddComponent<Image>();
			image3.sprite = GetStandardResources.mask;
			image3.type = Image.Type.Sliced;
			Image image4 = gameObject4.AddComponent<Image>();
			image4.sprite = GetStandardResources.standard;
			image4.type = Image.Type.Sliced;
			ScrollRect scrollRect = gameObject4.AddComponent<ScrollRect>();
			scrollRect.content = (RectTransform)gameObject6.transform;
			scrollRect.viewport = (RectTransform)gameObject5.transform;
			scrollRect.horizontal = false;
			scrollRect.movementType = ScrollRect.MovementType.Elastic;
			scrollRect.verticalScrollbar = component;
			scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
			scrollRect.verticalScrollbarSpacing = -3f;
			scrollRect.scrollSensitivity = 20f;
			Text text2 = gameObject2.AddComponent<Text>();
			SetDefaultTextValues(text2);
			text2.font = GetStandardResources.font;
			text2.alignment = TextAnchor.MiddleLeft;
			gameObject3.AddComponent<Image>().sprite = GetStandardResources.dropdown;
			Image image5 = gameObject.AddComponent<Image>();
			image5.sprite = GetStandardResources.standard;
			image5.color = s_DefaultSelectableColor;
			image5.type = Image.Type.Sliced;
			Dropdown dropdown = gameObject.AddComponent<Dropdown>();
			dropdown.targetGraphic = image5;
			SetDefaultColorTransitionValues(dropdown);
			dropdown.template = gameObject4.GetComponent<RectTransform>();
			dropdown.captionText = text2;
			dropdown.itemText = text;
			text2.text = defaultLabel;
			dropdown.options.Add(new Dropdown.OptionData
			{
				text = "Option A"
			});
			dropdown.options.Add(new Dropdown.OptionData
			{
				text = "Option B"
			});
			dropdown.options.Add(new Dropdown.OptionData
			{
				text = "Option C"
			});
			RectTransform component3 = gameObject2.GetComponent<RectTransform>();
			component3.anchorMin = Vector2.zero;
			component3.anchorMax = Vector2.one;
			component3.offsetMin = new Vector2(10f, 6f);
			component3.offsetMax = new Vector2(-25f, -7f);
			RectTransform component4 = gameObject3.GetComponent<RectTransform>();
			component4.anchorMin = new Vector2(1f, 0.5f);
			component4.anchorMax = new Vector2(1f, 0.5f);
			component4.sizeDelta = new Vector2(20f, 20f);
			component4.anchoredPosition = new Vector2(-15f, 0f);
			RectTransform component5 = gameObject4.GetComponent<RectTransform>();
			component5.anchorMin = new Vector2(0f, 0f);
			component5.anchorMax = new Vector2(1f, 0f);
			component5.pivot = new Vector2(0.5f, 1f);
			component5.anchoredPosition = new Vector2(0f, 2f);
			component5.sizeDelta = new Vector2(0f, 150f);
			RectTransform component6 = gameObject5.GetComponent<RectTransform>();
			component6.anchorMin = new Vector2(0f, 0f);
			component6.anchorMax = new Vector2(1f, 1f);
			component6.sizeDelta = new Vector2(-18f, 0f);
			component6.pivot = new Vector2(0f, 1f);
			RectTransform component7 = gameObject6.GetComponent<RectTransform>();
			component7.anchorMin = new Vector2(0f, 1f);
			component7.anchorMax = new Vector2(1f, 1f);
			component7.pivot = new Vector2(0.5f, 1f);
			component7.anchoredPosition = new Vector2(0f, 0f);
			component7.sizeDelta = new Vector2(0f, 28f);
			RectTransform component8 = gameObject7.GetComponent<RectTransform>();
			component8.anchorMin = new Vector2(0f, 0.5f);
			component8.anchorMax = new Vector2(1f, 0.5f);
			component8.sizeDelta = new Vector2(0f, 20f);
			RectTransform component9 = gameObject8.GetComponent<RectTransform>();
			component9.anchorMin = Vector2.zero;
			component9.anchorMax = Vector2.one;
			component9.sizeDelta = Vector2.zero;
			RectTransform component10 = gameObject9.GetComponent<RectTransform>();
			component10.anchorMin = new Vector2(0f, 0.5f);
			component10.anchorMax = new Vector2(0f, 0.5f);
			component10.sizeDelta = new Vector2(20f, 20f);
			component10.anchoredPosition = new Vector2(10f, 0f);
			RectTransform component11 = gameObject10.GetComponent<RectTransform>();
			component11.anchorMin = Vector2.zero;
			component11.anchorMax = Vector2.one;
			component11.offsetMin = new Vector2(20f, 1f);
			component11.offsetMax = new Vector2(-10f, -2f);
			gameObject4.AddComponent<DropdownScrollTemplate>();
			gameObject4.SetActive(value: false);
			return dropdown;
		}

		public static ScrollRect CreateScrollView(GameObject parent = null, string name = "Scroll View", LayoutGroupType layoutGroupType = LayoutGroupType.Vertical, bool addLayoutGroup = true)
		{
			GameObject gameObject = CreateUIElementRoot(name, new Vector2(200f, 200f));
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Viewport", gameObject);
			GameObject gameObject3 = CreateUIObject("Content", gameObject2);
			GameObject gameObject4 = CreateScrollbar().gameObject;
			gameObject4.name = "Scrollbar Horizontal";
			SetParentAndAlign(gameObject4, gameObject);
			gameObject4.GetComponent<Scrollbar>().SetDirection(Scrollbar.Direction.LeftToRight, includeRectLayouts: true);
			RectTransform component = gameObject4.GetComponent<RectTransform>();
			component.anchorMin = Vector2.zero;
			component.anchorMax = Vector2.right;
			component.pivot = Vector2.zero;
			component.sizeDelta = new Vector2(0f, component.sizeDelta.y);
			GameObject gameObject5 = CreateScrollbar().gameObject;
			gameObject5.name = "Scrollbar Vertical";
			SetParentAndAlign(gameObject5, gameObject);
			gameObject5.GetComponent<Scrollbar>().SetDirection(Scrollbar.Direction.BottomToTop, includeRectLayouts: true);
			RectTransform component2 = gameObject5.GetComponent<RectTransform>();
			component2.anchorMin = Vector2.right;
			component2.anchorMax = Vector2.one;
			component2.pivot = Vector2.one;
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, 0f);
			RectTransform component3 = gameObject2.GetComponent<RectTransform>();
			component3.anchorMin = Vector2.zero;
			component3.anchorMax = Vector2.one;
			component3.sizeDelta = Vector2.zero;
			component3.pivot = Vector2.up;
			RectTransform component4 = gameObject3.GetComponent<RectTransform>();
			component4.anchorMin = Vector2.up;
			component4.anchorMax = Vector2.one;
			component4.sizeDelta = new Vector2(0f, 300f);
			component4.pivot = Vector2.up;
			ScrollRect scrollRect = gameObject.AddComponent<ScrollRect>();
			scrollRect.content = component4;
			scrollRect.viewport = component3;
			scrollRect.horizontalScrollbar = gameObject4.GetComponent<Scrollbar>();
			scrollRect.verticalScrollbar = gameObject5.GetComponent<Scrollbar>();
			scrollRect.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
			scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
			scrollRect.horizontalScrollbarSpacing = -3f;
			scrollRect.verticalScrollbarSpacing = -3f;
			scrollRect.scrollSensitivity = 30 * ((LayoutGroupType.Vertical == layoutGroupType) ? 1 : (-1));
			Image image = gameObject.AddComponent<Image>();
			image.sprite = GetStandardResources.background;
			image.type = Image.Type.Sliced;
			image.color = s_PanelColor;
			gameObject2.AddComponent<Mask>().showMaskGraphic = false;
			Image image2 = gameObject2.AddComponent<Image>();
			image2.sprite = GetStandardResources.mask;
			image2.type = Image.Type.Sliced;
			if (addLayoutGroup)
			{
				switch (layoutGroupType)
				{
				case LayoutGroupType.Grid:
					gameObject3.AddComponent<GridLayoutGroup>();
					break;
				case LayoutGroupType.Horizontal:
					gameObject3.AddComponent<HorizontalLayoutGroup>();
					break;
				case LayoutGroupType.Vertical:
					gameObject3.AddComponent<VerticalLayoutGroup>();
					break;
				}
			}
			return scrollRect;
		}

		private static RectTransform SetAnchorsAndStretch(GameObject root)
		{
			RectTransform component = root.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0.5f, 0.5f);
			component.anchorMax = new Vector2(0.5f, 0.5f);
			component.anchoredPosition = Vector2.zero;
			return component;
		}

		public static UICircle AddCircle(GameObject parent = null, string name = "Circle")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ImageElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			return gameObject.AddComponent<UICircle>();
		}

		public static UISquircle AddSquircle(GameObject parent = null, string name = "Squircle")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ImageElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			return gameObject.AddComponent<UISquircle>();
		}

		public static RangeSlider AddRangeSlider(GameObject parent = null, string name = "Range Slider")
		{
			GameObject gameObject = CreateUIElementRoot(name, s_ThinElementSize);
			SetParentAndAlign(gameObject, parent);
			gameObject.layer = LayerMask.NameToLayer("UI");
			GameObject gameObject2 = CreateUIObject("Background", gameObject);
			GameObject gameObject3 = CreateUIObject("Fill Area", gameObject);
			GameObject gameObject4 = CreateUIObject("Fill", gameObject3);
			GameObject gameObject5 = CreateUIObject("Handle Slide Area", gameObject);
			GameObject gameObject6 = CreateUIObject("Low Handle", gameObject5);
			GameObject gameObject7 = CreateUIObject("High Handle", gameObject5);
			SetAnchorsAndStretch(gameObject);
			Image image = gameObject2.AddComponent<Image>();
			image.sprite = GetStandardResources.background;
			image.type = Image.Type.Sliced;
			image.fillCenter = false;
			RectTransform rectTransform = image.rectTransform;
			rectTransform.anchorMin = new Vector2(0f, 0.25f);
			rectTransform.anchorMax = new Vector2(1f, 0.75f);
			rectTransform.sizeDelta = Vector2.zero;
			RectTransform rectTransform2 = SetAnchorsAndStretch(gameObject3);
			rectTransform2.anchorMin = new Vector2(0f, 0.25f);
			rectTransform2.anchorMax = new Vector2(1f, 0.75f);
			rectTransform2.offsetMin = new Vector2(5f, 0f);
			rectTransform2.offsetMax = new Vector2(-5f, 0f);
			RectTransform rectTransform3 = SetAnchorsAndStretch(gameObject4);
			Image image2 = gameObject4.AddComponent<Image>();
			image2.sprite = GetStandardResources.standard;
			image2.type = Image.Type.Sliced;
			image2.fillCenter = true;
			rectTransform3.offsetMin = new Vector2(-5f, 0f);
			rectTransform3.offsetMax = new Vector2(5f, 0f);
			RectTransform rectTransform4 = SetAnchorsAndStretch(gameObject5);
			rectTransform4.anchorMin = new Vector2(0f, 0.5f);
			rectTransform4.anchorMax = new Vector2(1f, 0.5f);
			rectTransform4.offsetMin = new Vector2(10f, -10f);
			rectTransform4.offsetMax = new Vector2(-10f, 10f);
			RectTransform rectTransform5 = SetAnchorsAndStretch(gameObject6);
			gameObject6.AddComponent<Image>().sprite = GetStandardResources.knob;
			rectTransform5.sizeDelta = new Vector2(20f, 0f);
			RectTransform rectTransform6 = SetAnchorsAndStretch(gameObject7);
			gameObject7.AddComponent<Image>().sprite = GetStandardResources.knob;
			rectTransform6.sizeDelta = new Vector2(20f, 0f);
			RangeSlider rangeSlider = gameObject.AddComponent<RangeSlider>();
			rangeSlider.FillRect = rectTransform3;
			rangeSlider.LowHandleRect = rectTransform5;
			rangeSlider.HighHandleRect = rectTransform6;
			rangeSlider.LowValue = rangeSlider.MinValue;
			rangeSlider.HighValue = rangeSlider.MaxValue;
			rangeSlider.targetGraphic = image2;
			return rangeSlider;
		}
	}
}
