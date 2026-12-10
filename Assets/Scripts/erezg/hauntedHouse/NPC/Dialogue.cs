using System.Collections.Generic;
using UnityEngine;

namespace erezg.hauntedHouse.NPC
{
public class Dialogue : MonoBehaviour {
    [SerializeField] private string characterName;
    [SerializeField] private Color characterNameColor = Color.white;
    [SerializeField] private List<string> dialogueText;
}}
