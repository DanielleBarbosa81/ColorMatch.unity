using UnityEngine;
using UnityEngine.EventSystems;

public class ArrastarESoltar : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 posicaoInicial;
    private Transform paiOriginal;

    public void OnBeginDrag(PointerEventData evento)
    {
        posicaoInicial = transform.position;
        paiOriginal = transform.parent;
        transform.SetParent(transform.root); // Libera do layout para mover livremente
    }

    public void OnDrag(PointerEventData evento)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData evento)
    {
        Slot slot = evento.pointerEnter?.GetComponent<Slot>();
        if (slot != null && slot.etiquetaDeCor == this.tag)
        {
            transform.position = slot.transform.position;
            slot.AoReceberObjetoCorreto();
        }
        else
        {
            transform.position = posicaoInicial;
            GerenciadorDeJogo.Instancia.TocarSomDeErro();
        }

        transform.SetParent(paiOriginal);
    }
}
