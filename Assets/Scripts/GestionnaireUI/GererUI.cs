using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GererUI : MonoBehaviour
{
    [Header("Affichage inventaire")]
    public TextMeshProUGUI TextBallonBase;
    public TextMeshProUGUI TextBallonSuper;
    public TextMeshProUGUI TextBallonMega;
    public Slider sliderPuissance;
    public TextMeshProUGUI textPuissance;
    public TextMeshProUGUI textArgent;

    [SerializeField]
    public TextMeshProUGUI textInfo;

    public void UpdateUI(int nbBallonsBase, int nbBallonSuper, int nbBallonMega, int puissance, int argent)
    {
        TextBallonBase.text = nbBallonsBase.ToString();
        TextBallonSuper.text = nbBallonSuper.ToString();
        TextBallonMega.text = nbBallonMega.ToString();
        sliderPuissance.value = puissance;
        textPuissance.text = "Puissance tir : " + puissance + "%";
        sliderPuissance.value = puissance;
        textArgent.text = argent.ToString();
    }

    public void AfficherInfo(string info, int? delaiAffichage = null)
    {
        textInfo.text = info;

        if (delaiAffichage.HasValue)
        {
            StartCoroutine(RetirerInfoApresDelai(delaiAffichage.Value));
        }
    }

    private IEnumerator RetirerInfoApresDelai(int delai)
    {
        yield return new WaitForSeconds(delai);
        CacherInfo();
    }

    public void CacherInfo()
    {
        textInfo.text = string.Empty;
    }

    public void UpdateBallonSelectionne(int typeBallon)
    {
        switch(typeBallon)
            {
            case 1:
                TextBallonBase.color = Color.yellow;
                TextBallonSuper.color = Color.white;
                TextBallonMega.color = Color.white;
                break;
            case 2:
                TextBallonBase.color = Color.white;
                TextBallonSuper.color = Color.yellow;
                TextBallonMega.color = Color.white;
                break;
            case 3:
                TextBallonBase.color = Color.white;
                TextBallonSuper.color = Color.white;
                TextBallonMega.color = Color.yellow;
                break;
        }

    }
}
