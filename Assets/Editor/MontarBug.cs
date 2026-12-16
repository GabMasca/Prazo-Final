using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MontarBug
{
    [MenuItem("Prazo Final/Montar bug no Quarto")]
    public static void Montar()
    {
        var cena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (cena.name != "Quarto" || cena.isDirty || EditorApplication.isPlaying)
            throw new System.Exception("Salve e abra Quarto fora do Play.");
        var player = GameObject.Find("Player");
        if (!player || GameObject.Find("Bug") || player.GetComponent<VidaPlayer>())
            throw new System.Exception("Confira se Player existe e se o bug já foi montado.");

        var modelo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bug.prefab");
        if (!modelo)
        {
            var a = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Bug0.png");
            var b = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Bug1.png");
            if (!a || !b) throw new System.Exception("Sprites do bug ausentes");
            var clip = new AnimationClip { frameRate = 6 };
            var curva = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, curva, new [] {
                new ObjectReferenceKeyframe {time = 0, value = a},
                new ObjectReferenceKeyframe {time = 1f/6f, value = b},
                new ObjectReferenceKeyframe {time = 2f/6f, value = a}
            });
            var config = AnimationUtility.GetAnimationClipSettings(clip);
            config.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip,config);
            AssetDatabase.CreateAsset(clip,"Assets/Animations/Bug.anim");
            var controller = AnimatorController.CreateAnimatorControllerAtPath("Assets/Animations/Bug.controller");
            controller.AddMotion(clip);
            var obj = new GameObject("Bug");
            var sprite = obj.AddComponent<SpriteRenderer>();
            sprite.sprite = a;
            sprite.sortingOrder = 4;
            obj.AddComponent<Animator>().runtimeAnimatorController = controller;
            obj.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            var caixa = obj.AddComponent<BoxCollider2D>();
            caixa.isTrigger = true;
            caixa.size = new Vector2(.68f,.62f);
            obj.AddComponent<Bug>();
            modelo = PrefabUtility.SaveAsPrefabAsset(obj, "Assets/Prefabs/Bug.prefab");
            Object.DestroyImmediate(obj);
        }
        var bug = (GameObject)PrefabUtility.InstantiatePrefab(modelo);
        bug.transform.position = new Vector3(-.1f,-3.1f,0);
        PrefabUtility.RecordPrefabInstancePropertyModifications(bug.transform);
        var audio = player.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.volume = .8f;
        var vida = player.AddComponent<VidaPlayer>();
        vida.somDano = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Dano.wav");
        vida.somColeta = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Coleta.wav");
        if (!vida.somDano || !vida.somColeta) throw new System.Exception("Faltou áudio");
        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        AssetDatabase.SaveAssets();
    }
}
