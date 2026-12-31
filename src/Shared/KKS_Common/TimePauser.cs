using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KKS_Common
{
	internal class TimePauser
	{
		private List<Selectable> _pause_selectables = new List<Selectable>();

		private List<Behaviour> _pause_objects = new List<Behaviour>();

		private List<Rigidbody> _RigidBodies = new List<Rigidbody>();

		private List<Vector3> _RigidBodyVelocities = new List<Vector3>();

		private List<Vector3> _RigidBodyAngularVelocities = new List<Vector3>();

		private GameObject _excludeObject;

		public TimePauser()
		{
		}

		public TimePauser(GameObject excludeObject)
		{
			_excludeObject = excludeObject;
		}

		public void PauseUI()
		{
			Pause(UIObject());
		}

		public void PauseGame()
		{
			Pause(GmObject());
		}

		public void Resume()
		{
			_pause_selectables.ForEach(delegate(Selectable o)
			{
				o.interactable = true;
			});
			_pause_objects.ForEach(delegate(Behaviour o)
			{
				o.enabled = true;
			});
			for (int num = 0; num < _RigidBodies.Count; num++)
			{
				_RigidBodies[num].WakeUp();
				_RigidBodies[num].velocity = _RigidBodyVelocities[num];
				_RigidBodies[num].angularVelocity = _RigidBodyAngularVelocities[num];
			}
		}

		private void Pause(GameObject[] objs)
		{
			foreach (GameObject gameObject in objs)
			{
				if (!IsExclude(gameObject))
				{
					Selectable[] collection = Array.FindAll(gameObject.GetComponentsInChildren<Selectable>(), (Selectable cmp) => cmp.interactable);
					_pause_selectables.AddRange(collection);
					Behaviour[] collection2 = Array.FindAll(gameObject.GetComponentsInChildren<Behaviour>(), (Behaviour cmp) => !(cmp is UIBehaviour) && cmp.enabled);
					_pause_objects.AddRange(collection2);
					_RigidBodies.AddRange(Array.FindAll(gameObject.GetComponentsInChildren<Rigidbody>(), (Rigidbody cmp) => !cmp.IsSleeping()));
					_RigidBodyVelocities = new List<Vector3>(_RigidBodies.Count);
					_RigidBodyAngularVelocities = new List<Vector3>(_RigidBodies.Count);
					for (int num = 0; num < _RigidBodies.Count; num++)
					{
						_RigidBodyVelocities[num] = _RigidBodies[num].velocity;
						_RigidBodyAngularVelocities[num] = _RigidBodies[num].angularVelocity;
						_RigidBodies[num].Sleep();
					}
				}
			}
			_pause_selectables.ForEach(delegate(Selectable o)
			{
				o.interactable = false;
			});
			_pause_objects.ForEach(delegate(Behaviour o)
			{
				o.enabled = false;
			});
		}

		private bool IsExclude(GameObject obj)
		{
			if (_excludeObject == obj)
			{
				return true;
			}
			if (obj.GetComponent<Camera>() != null)
			{
				return true;
			}
			if (obj.GetComponent<Light>() != null)
			{
				return true;
			}
			if (obj.GetComponent<EventSystem>() != null)
			{
				return true;
			}
			return false;
		}

		private static GameObject[] Root()
		{
			return Array.FindAll(UnityEngine.Object.FindObjectsOfType<GameObject>(), (GameObject item) => item.transform.parent == null);
		}

		private static GameObject[] UIObject()
		{
			GameObject[] array = Array.FindAll(Root(), (GameObject obj) => obj.GetComponent<Canvas>() != null);
			List<GameObject> list = new List<GameObject>();
			for (int num = 0; num < array.Length; num++)
			{
				for (int num2 = 0; num2 < array[num].transform.childCount; num2++)
				{
					list.Add(array[num].transform.GetChild(num2).gameObject);
				}
			}
			return list.ToArray();
		}

		private static GameObject[] GmObject()
		{
			return Array.FindAll(Root(), (GameObject obj) => obj.GetComponent<Canvas>() == null);
		}
	}
}
