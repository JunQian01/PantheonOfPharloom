using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityExplorer;

namespace PantheonOfPharloom
{
    public static class GameObjectUtil
    {
        static List<GameObject> FindGameObject(string name)
        {

            List<GameObject> roots = new List<GameObject>();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                ExplorerCore.Log($"checkjing scene {SceneManager.GetSceneAt(i).name}");
                var res =  SceneManager.GetSceneAt(i).GetRootGameObjects().FirstOrDefault(x => x.name == name);
                if (res != null)
                {
                    roots.Add(res);
                }
            }
            return roots;
        }

        static Transform FindChild(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                var child_transform = parent.GetChild(i);
                if (child_transform.name == name)
                {
                    return child_transform;
                }
            }
            return null;
        }
        public static GameObject FindGameObjectFromScene(string path)
        {
            var split = path.Split("/");
            var go = FindGameObject(split[0]);

            if (go.Count == 0)
            {
                ExplorerCore.Log($"could not found core object.... {split[0]}");
                return null;
            }


            foreach (var root in go)
            {

                bool ret = true;
                var parent = root.transform;
                foreach (var child_name in split.Skip(1))
                {
                    parent = FindChild(parent, child_name);
                    if (parent == null)
                    {
                        ret = false;
                        break;
                    }
                }

                if (ret)
                {
                    return parent.gameObject;
                }
            }
            return null;
        }
    }
}