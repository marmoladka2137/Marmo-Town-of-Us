using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.All,AllowMultiple=true)]
    public class HarmonyPatch:Attribute
    {
        public HarmonyPatch(){}
        public HarmonyPatch(Type type,string method){}
    }
    public class HarmonyPrefix:Attribute;
    public class HarmonyPostfix:Attribute;
}
namespace Il2CppSystem.Collections
{
    public interface IEnumerator { bool MoveNext(); object Current {get;} }
}
namespace BepInEx.Unity.IL2CPP.Utils.Collections
{
    public static class EnumeratorExtensions
    {
        private class Wrapper(System.Collections.IEnumerator enumerator):Il2CppSystem.Collections.IEnumerator
        {
            public bool MoveNext()=>enumerator.MoveNext();
            public object Current=>enumerator.Current;
        }
        public static Il2CppSystem.Collections.IEnumerator WrapToIl2Cpp(this System.Collections.IEnumerator enumerator)=>new Wrapper(enumerator);
    }
}
namespace UnityEngine
{
    public class Object
    {
        public static implicit operator bool(Object? value)=>value!=null;
        public static T Instantiate<T>(T source,Transform parent,bool worldSpace) where T:PassiveButton
        {
            var clone=new PassiveButton();
            clone.transform.parent=parent;
            clone.transform.position=source.transform.position;
            clone.collider.Height=source.collider.Height;
            clone.SelectButton(source.IsSelected());
            return (T)clone;
        }
        public static void Destroy(Object obj){}
    }
    public record struct Vector2(float x,float y);
    public record struct Vector3(float x,float y,float z)
    {
        public static Vector3 operator +(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);
        public static Vector3 operator *(Vector3 a,float f)=>new(a.x*f,a.y*f,a.z*f);
    }
    public class GameObject:Object
    {
        public string name="";
        public Transform transform;
        public bool activeSelf=true;
        public bool activeInHierarchy=>activeSelf&&(transform.parent?.gameObject.activeInHierarchy??true);
        public GameObject(){transform=new Transform(this);}
        public Collider2D? Collider;
        public PassiveButton? Button;
        public void SetActive(bool active)=>activeSelf=active;
        public T? GetComponentInChildren<T>(bool includeInactive) where T:class=>Collider as T;
    }
    public class Transform(GameObject owner):Object
    {
        public GameObject gameObject=owner;
        public Vector3 position;
        public Vector3 localScale=new(1,1,1);
        private Transform? parentValue;
        private readonly List<Transform> children=[];
        public Transform? parent
        {
            get=>parentValue;
            set{parentValue?.children.Remove(this);parentValue=value;value?.children.Add(this);}
        }
        public bool IsChildOf(Transform ancestor)=>this==ancestor||(parent?.IsChildOf(ancestor)??false);
        public Transform? Find(string name)=>children.FirstOrDefault(x=>x.gameObject.name==name);
        public T? GetComponent<T>() where T:class=>gameObject.Button as T;
        public int ChildCount(string name)=>children.Count(x=>x.gameObject.name==name);
    }
    public record struct Bounds(Vector3 center,Vector3 size)
    {
        public Vector3 extents=>new(size.x/2,size.y/2,size.z/2);
    }
    public class Collider2D(GameObject owner):Object
    {
        public float Height=.5f;
        public Bounds bounds=>new(owner.transform.position,new(2,Height,0));
    }
}
namespace UnityEngine.Events
{
    public delegate void UnityAction();
    public class UnityEvent
    {
        private readonly List<UnityAction> actions=[];
        public void AddListener(UnityAction action)=>actions.Add(action);
        public void Invoke(){foreach(var action in actions)action();}
    }
}
namespace UnityEngine.UI { public class Button { public class ButtonClickedEvent:UnityEvent; } }
namespace TMPro
{
    public class TextMeshPro:UnityEngine.Object
    {
        public string text="";
        public bool enableAutoSizing;
        public float fontSizeMin,fontSizeMax;
    }
}
public class UiElement:UnityEngine.Object;
public sealed class TextTranslatorTMP:UnityEngine.Object {public bool enabled;}
public class PassiveButton:UiElement
{
    public GameObject gameObject=new();
    public Transform transform=>gameObject.transform;
    public string name {get=>gameObject.name;set=>gameObject.name=value;}
    public Collider2D collider;
    public Button.ButtonClickedEvent OnClick=new();
    public UnityEvent OnMouseOver=new(),OnMouseOut=new();
    public TextMeshPro buttonText=new();
    private bool selected;
    public bool Clickable;
    public PassiveButton(){gameObject.Button=this;collider=new(gameObject);gameObject.Collider=collider;}
    public void SelectButton(bool value)=>selected=value;
    public bool IsSelected()=>selected;
    public void SetButtonEnableState(bool value)=>Clickable=value;
    public T? GetComponentInChildren<T>(bool includeInactive) where T:class=>(buttonText as T)??(collider as T);
    public T[] GetComponentsInChildren<T>(bool includeInactive)=>typeof(T)==typeof(TextMeshPro)?new[]{(T)(object)buttonText}:[];
}
public class CreateGameOptions:UnityEngine.Object
{
    public PassiveButton[] modeButtons=[];
    public GameObject? serverButton;
    public GameObject[] contentObjects=[];
    public List<UiElement> ControllerSelectable=[];
    public void Start(){}
    public void Show(){}
    public void OpenTab(bool chat){}
    public Il2CppSystem.Collections.IEnumerator CoShow()=>throw new NotSupportedException();
}
namespace TouMarmo.Modules.TrollLobby { public static class TrollRuntime{public static bool CreationEnabled;} }
