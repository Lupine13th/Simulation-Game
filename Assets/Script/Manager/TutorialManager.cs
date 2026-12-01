using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : SingletonManager<TutorialManager>
{
    [Header("チュートリアルで順番に出るUIのリスト")]
    [SerializeField] private List<GameObject> m_TutorialUIList = new List<GameObject>();
}
