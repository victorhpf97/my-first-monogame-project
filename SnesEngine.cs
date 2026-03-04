using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using nkast.Aether.Physics2D.Dynamics; // Namespace direto
using nkast.Aether.Physics2D.Collision.Shapes;

public abstract class SnesEngine : Game
{
    // Constantes e Campos Protegidos
    protected const float MetrosParaPixels = 64f;
    protected GraphicsDeviceManager Graphics;
    protected SpriteBatch SpriteBatch;
    private Texture2D _pixelDebug;

    // Propriedades do Jogo
    protected World MundoFisico { get; private set; }
    protected Body CorpoPlayer { get; private set; }
    protected KeyboardState Teclado;

    protected bool MostrarHitboxes = true;
    protected float ForcaPulo = -12f;
    protected float VelocidadeAndar = 8f;

    public SnesEngine()
    {
        Graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        MundoFisico = new World(new Vector2(0, 35f)); // Gravidade
    }

    protected abstract void InicializarJogo();
    protected abstract void AtualizarLogica(float dt);
    protected abstract void DesenharMundo();

    protected void ConfigurarTela(int largura, int altura, bool mostrarHitboxes)
    {
        Graphics.PreferredBackBufferWidth = largura;
        Graphics.PreferredBackBufferHeight = altura;
        Graphics.ApplyChanges();
        MostrarHitboxes = mostrarHitboxes;
    }

    protected override void Initialize()
    {
        InicializarJogo();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        SpriteBatch = new SpriteBatch(GraphicsDevice);
        _pixelDebug = new Texture2D(GraphicsDevice, 1, 1);
        _pixelDebug.SetData([Color.White]);
    }

    [Obsolete]
    protected void CriarCorpoPlayer(Vector2 posPixels, float largura, float altura)
    {
        var posMetros = posPixels / MetrosParaPixels;
        CorpoPlayer = MundoFisico.CreateRectangle(largura / MetrosParaPixels, altura / MetrosParaPixels, 1f, posMetros);
        CorpoPlayer.BodyType = BodyType.Dynamic;
        CorpoPlayer.FixedRotation = true;
        CorpoPlayer.SetFriction(0f);
    }

    protected void AdicionarPlataformaFisica(float x, float y, float largura, float altura)
    {
        // O Aether usa o centro do retângulo para a posição
        Vector2 centroPixels = new(x + largura / 2f, y + altura / 2f);
        var p = MundoFisico.CreateRectangle(largura / MetrosParaPixels, altura / MetrosParaPixels, 1f, centroPixels / MetrosParaPixels);
        p.BodyType = BodyType.Static;
    }

    protected override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Teclado = Keyboard.GetState();

        MundoFisico.Step(deltaTime);
        if (CorpoPlayer != null) ProcessarMovimentoPlayer();

        AtualizarLogica(deltaTime);
        base.Update(gameTime);
    }

    private void ProcessarMovimentoPlayer()
    {
        Vector2 velocidade = CorpoPlayer.LinearVelocity;

        // Movimentação Horizontal
        float move = (Teclado.IsKeyDown(Keys.Right) ? 1 : 0) - (Teclado.IsKeyDown(Keys.Left) ? 1 : 0);
        velocidade.X = move * VelocidadeAndar;

        // Pulo Simples (Checa se a velocidade vertical é quase zero para permitir novo pulo)
        if (Teclado.IsKeyDown(Keys.Space) && Math.Abs(CorpoPlayer.LinearVelocity.Y) < 0.01f)
            velocidade.Y = ForcaPulo;

        CorpoPlayer.LinearVelocity = velocidade;
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp);

        DesenharMundo();
        if (MostrarHitboxes) RenderizarDebug();

        SpriteBatch.End();
        base.Draw(gameTime);
    }

    private void RenderizarDebug()
    {
        foreach (var corpo in MundoFisico.BodyList)
        {
            foreach (var fixture in corpo.FixtureList)
            {
                if (fixture.Shape is PolygonShape poly)
                {
                    // 1. Armazena o retorno em uma variável local (agora ela é "assinável")
                    var transform = corpo.GetTransform();

                    // 2. Passa a variável local com o prefixo 'ref'
                    poly.ComputeAABB(out var bounds, ref transform, 0);

                    // O restante permanece igual
                    var size = (bounds.UpperBound - bounds.LowerBound) * MetrosParaPixels;
                    var pos = bounds.LowerBound * MetrosParaPixels;

                    var rect = new Rectangle((int)pos.X, (int)pos.Y, (int)size.X, (int)size.Y);
                    var cor = (corpo.BodyType == BodyType.Dynamic) ? Color.Red * 0.5f : Color.Green * 0.7f;

                    SpriteBatch.Draw(_pixelDebug, rect, cor);
                }
            }
        }
    }
}