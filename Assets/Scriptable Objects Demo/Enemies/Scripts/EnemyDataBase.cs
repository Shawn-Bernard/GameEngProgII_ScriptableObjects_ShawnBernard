using NUnit.Framework;
using System;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemies Data List", menuName = "Scriptable Objects/Enemies Data List")]
public class EnemyDataBase : ScriptableObject
{
    public EnemyData[] enemies;

    public Vector3[] positions;



}
