using UnityEngine;

public class Slot : MonoBehaviour
{
    public string etiquetaDeCor; // Exemplo: "Vermelho", "Azul", "Verde"

    public void AoReceberObjetoCorreto()
    {
        GerenciadorDeJogo.Instancia.TocarSomDeAcerto();
        // Aqui você pode adicionar efeitos visuais ou animações
    }
}
