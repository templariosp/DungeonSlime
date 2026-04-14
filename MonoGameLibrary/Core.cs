using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Audio;
using MonoGameLibrary.Input;
using MonoGameLibrary.Scenes;
using System;

namespace MonoGameLibrary;

public class Core : Game
{
    /// <summary>
    /// Pega a referência para a instância do Core
    /// </summary>
    internal static Core s_instance;

    // The scene that is currently active.
    private static Scene s_activeScene;

    // The next scene to switch to, if there is one.
    private static Scene s_nextScene;

    /// <summary>
    /// Pega o dispositivo de controle gráfico de apresentação dos gráficos
    /// </summary>
    public static GraphicsDeviceManager Graphics { get; private set; }

    /// <summary>
    /// Pega o dispositivo gráfico usado para criar recursos gráficos e produzir renderizações primitivas
    /// </summary>
    public static new GraphicsDevice GraphicsDevice { get; private set; }

    /// <summary>
    /// Pega o processador de sprites utilizado para renderização 2D
    /// </summary>
    public static SpriteBatch SpriteBatch { get; private set; }

    /// <summary>
    /// Pega o gerenciador de conteúdo utilizado para carregar assets globais
    /// </summary>
    public static new ContentManager Content { get; private set; }

    /// <summary>
    /// Gets a reference to the input management system.
    /// </summary>
    public static InputManager Input { get; private set; }

    /// <summary>
    /// Gets or Sets a value that indicates if the game should exit when the esc key on the keyboard is pressed.
    /// </summary>
    public static bool ExitOnEscape { get; set; }

    /// <summary>
    /// Gets a reference to the audio control system.
    /// </summary>
    public static AudioController Audio { get; private set; }

    /// <summary>
    /// Cria uma nova instância de Core
    /// </summary>
    /// <param name="title">O título que irá ser exibido na barra de título da janela do jogo</param>
    /// <param name="width">A largura inicial, em pixels, da janela do jogo</param>
    /// <param name="height">A altura inicial, em pixels, da janela do jogo</param>
    /// <param name="fullScreen">Indica se o jogo deve iniviar em modo fullscreen</param>
    public Core (string title, int width, int height, bool fullScreen)
    {
        // Garante que múltiplos cores nãos sejam criados
        if (s_instance != null)
        {
            throw new InvalidOperationException($"Somente uma operação single Core pode ser criada");
        }

        // Armazena a referência global de acesso de membro para a engine
        s_instance = null;

        // cria um novo gerenciador de dispositivo gráfico
        Graphics = new GraphicsDeviceManager(this);

        // Define os padrões gráficos
        Graphics.PreferredBackBufferWidth = width;
        Graphics.PreferredBackBufferHeight = height;
        Graphics.IsFullScreen = fullScreen;

        // Aplica as mudanças de apresentação gráficas
        Graphics.ApplyChanges();

        // Define o título da janela
        Window.Title = title;

        // Define a referência do gerenciador de conteúdo do Core para a base do Jogo
        Content = base.Content;

        // Define a base raiz do conteúdo
        Content.RootDirectory = "Content";

        // Mouse é visível por padrão
        IsMouseVisible = true;

        // Exit on escape is true by default
        ExitOnEscape = true;
    }

    protected override void Initialize()
    {
        base.Initialize();

        // Define a referência do dispositivo gráfico do Core para a base do Jogo
        GraphicsDevice = base.GraphicsDevice;

        // Cria uma instância do sprite batch
        SpriteBatch = new SpriteBatch(GraphicsDevice);

        // Create a new input manager.
        Input = new InputManager();

        // Create a new audio controller.
        Audio = new AudioController();
    }

    protected override void UnloadContent()
    {
        // Dispose of the audio controller.
        Audio.Dispose();

        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        // Update the input manager.
        Input.Update(gameTime);

        // Update the audio controller.
        Audio.Update();

        if (ExitOnEscape && Input.Keyboard.IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        // if there is a next scene waiting to be switch to, then transition
        // to that scene.
        if (s_nextScene != null)
        {
            TransitionScene();
        }

        // If there is an active scene, update it.
        if (s_activeScene != null)
        {
            s_activeScene.Update(gameTime);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // If there is an active scene, draw it.
        if (s_activeScene != null)
        {
            s_activeScene.Draw(gameTime);
        }

        base.Draw(gameTime);
    }

    public static void ChangeScene(Scene next)
    {
        // Only set the next scene value if it is not the same
        // instance as the currently active scene.
        if (s_activeScene != next)
        {
            s_nextScene = next;
        }
    }

    private static void TransitionScene()
    {
        // If there is an active scene, dispose of it.
        if (s_activeScene != null)
        {
            s_activeScene.Dispose();
        }

        // Force the garbage collector to collect to ensure memory is cleared.
        GC.Collect();

        // Change the currently active scene to the new scene.
        s_activeScene = s_nextScene;

        // Null out the next scene value so it does not trigger a change over and over.
        s_nextScene = null;

        // If the active scene now is not null, initialize it.
        // Remember, just like with Game, the Initialize call also calls the
        // Scene.LoadContent
        if (s_activeScene != null)
        {
            s_activeScene.Initialize();
        }
    }
}