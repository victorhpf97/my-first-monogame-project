using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

public class Jogo : SnesEngine
{
    private readonly Vector2 _posicaoInicial = new(200, 100);

    protected override void InicializarJogo()
    {
        ConfigurarTela(1280, 720, mostrarHitboxes: true);

        // Criar o Personagem
        CriarCorpoPlayer(_posicaoInicial, largura: 60, altura: 110);

        // Configurar Atributos (Pulo negativo pois no Y o topo é 0)
        VelocidadeAndar = 10f;
        ForcaPulo = -15f;

        CriarCenario();
    }

    private void CriarCenario()
    {
        // Chão
        AdicionarPlataformaFisica(0, 650, 2000, 70);

        // Plataformas suspensas
        AdicionarPlataformaFisica(400, 500, 200, 30);
        AdicionarPlataformaFisica(700, 350, 200, 30);
        AdicionarPlataformaFisica(1000, 200, 200, 30);
    }

    protected override void AtualizarLogica(float dt)
    {
        // Resetar o player se cair no abismo
        if (CorpoPlayer != null && CorpoPlayer.Position.Y > 25) 
        {
            ResetarPlayer();
        }

        if (Teclado.IsKeyDown(Keys.Escape)) Exit();
    }

    private void ResetarPlayer()
    {
        CorpoPlayer.Position = _posicaoInicial / MetrosParaPixels;
        CorpoPlayer.LinearVelocity = Vector2.Zero;
    }

    protected override void DesenharMundo() { /* Render de sprites aqui */ }
}