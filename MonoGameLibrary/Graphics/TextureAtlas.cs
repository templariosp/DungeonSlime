using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace MonoGameLibrary.Graphics;

public class TextureAtlas 
{
    private Dictionary<string, TextureRegion> _regions;

    /// <summary>
    /// Pega ou seta a fonte de textura representada por esse atlas de textura.
    /// </summary>
    public Texture2D Texture { get; set; }

    /// <summary>
    /// Armazena as animações adicionadas nesse atlas.
    /// </summary>
    private Dictionary<string, Animation> _animations;

    /// <summary>
    /// Cria um novo atlas de textura.
    /// </summary>
    public TextureAtlas()
    {
        _regions = new Dictionary<string, TextureRegion>();
        _animations = new Dictionary<string, Animation>();
    }

    /// <summary>
    /// Cria um novo atlas de textura utilizando a textura selecionada.
    /// </summary>
    /// <param name="texture">A textura fonte que será representada no atlas.</param>
    public TextureAtlas(Texture2D texture)
    {
        Texture = texture;
        _regions = new Dictionary<string, TextureRegion>();
        _animations = new Dictionary<string, Animation>();
    }

    /// <summary>
    /// Cria uma nova região e a adiciona neste novo atlas.
    /// </summary>
    /// <param name="name">O nome que será dado para essa textura de região.</param>
    /// <param name="x">A posição X da coordenada topo-esquerdo relativo à ponta da região da textura.</param>
    /// <param name="y">A posição X da coordenada topo-esquerdo relativo à ponta da região da textura.</param>
    /// <param name="width">A largura, em pixels, da região.</param>
    /// <param name="height">A altura, em pixels, da região.</param>
    public void AddRegion(string name, int x, int y, int width, int height)
    {
        TextureRegion region = new TextureRegion(Texture, x, y, width, height);
        _regions.Add(name, region);
    }

    /// <summary>
    /// Pega a região deste atlas de textura com um nome específico.
    /// </summary>
    /// <param name="name">O nome da região a ser retornado.</param>
    /// <returns>A textura de região com o nome específico.</returns>
    public TextureRegion GetRegion(string name)
    {
        return _regions[name];
    }

    /// <summary>
    /// Remove uma região desse atlas de textura com um nome específico.
    /// </summary>
    /// <param name="name">O nome da região a ser removida.</param>
    /// <returns></returns>
    public bool RemoveRegion(string name)
    {
        return _regions.Remove(name);
    }

    /// <summary>
    /// Remove todas as texturas de região desse atlas.
    /// </summary>
    public void Clear()
    {
        _regions.Clear();
    }

    /// <summary>
    /// Cria um novo atlas de textura baseado no arquivo de configuração XML do atlas.
    /// </summary>
    /// <param name="content">O gerenciador de conteúdo utilizado para carregar a textura para o atlas.</param>
    /// <param name="fileName">O caminho para o aquivo XML, relativo ao conteúdo do diretório raiz.</param>
    /// <returns>O atlas de textura criado para esse método.</returns>
    public static TextureAtlas FromFile(ContentManager content, string fileName)
    {
        TextureAtlas atlas = new TextureAtlas();

        string filePath = Path.Combine(content.RootDirectory, fileName);

        using (Stream stream = TitleContainer.OpenStream(filePath))
        {
            using (XmlReader reader = XmlReader.Create(stream))
            {
                XDocument doc = XDocument.Load(reader);
                XElement root = doc.Root;

                // O elemento <Texture> contem o caminho da Texture2D que será carregado.
                // Então nós iremos retornar o valor para usar o gerenciador de conteúdo para carregar a textura.
                string texturePath = root.Element("Texture").Value;
                atlas.Texture = content.Load<Texture2D>(texturePath);

                // O elemento <Regions> contém elementos <Region> individuais, cada um descrevendo uma diferente textura de região dentro do atlas.
                //
                // Exemplo:
                // <Regions>
                //      <Region name="spriteOne" x="0" y="0" width="32" height="32" />
                //      <Region name="spriteTwo" x="32" y="0" width="32" height="32" />
                // </Regions>
                //
                // Então nós retornamos todos os elementos <Region> num loop através de cada um e geramos uma nova instância de TextureRegion
                // e adicionamos neste atlas.
                var regions = root.Element("Regions")?.Elements("Region");

                if (regions != null)
                {
                    foreach (var region in regions)
                    {
                        string name = region.Attribute("name")?.Value;
                        int x = int.Parse(region.Attribute("x")?.Value ?? "0");
                        int y = int.Parse(region.Attribute("y")?.Value ?? "0");
                        int width = int.Parse(region.Attribute("width")?.Value ?? "0");
                        int height = int.Parse(region.Attribute("height")?.Value ?? "0");

                        if (!string.IsNullOrEmpty(name))
                        {
                            atlas.AddRegion(name, x, y, width, height);
                        }
                    }
                }

            // O elemento <Animations> contém elementos individuais <Animation>, cada um descrevendo uma animação diferente dentro do atlas.
            //
            // Exemplo:
            // <Animations>
            //      <Animation name="animation" delay="100">
            //          <Frame region="spriteOne" />
            //          <Frame region="spriteTwo" />
            //      </Animation>
            // </Animations>
            //
            // Então nós retornamos todos os elementos <Animation> num looping e para cada um geramos uma nova instância
            // de Animação que é adicionada no atlas.
            var animationElements = root.Element("Animations").Elements("Animation");

            if (animationElements != null)
            {
                foreach (var animationElement in animationElements)
                {
                    string name = animationElement.Attribute("name")?.Value;
                    float delayInMilliseconds = float.Parse(animationElement.Attribute("delay")?.Value ?? "0");
                    TimeSpan delay = TimeSpan.FromMilliseconds(delayInMilliseconds);

                    List<TextureRegion> frames = new List<TextureRegion>();

                    var frameElements = animationElement.Elements("Frame");

                    if (frameElements != null)
                    {
                        foreach (var frameElement in frameElements)
                        {
                            string regionName = frameElement.Attribute("region").Value;
                            TextureRegion region = atlas.GetRegion(regionName);
                            frames.Add(region);
                        }
                    }

                    Animation animation = new Animation(frames, delay);
                    atlas.AddAnimation(name, animation);
                }
            }

                return atlas;
            }
        }
    }

    /// <summary>
    /// Cria um novo sprite usando a região deste atlas de textura com oum nome específico.
    /// </summary>
    /// <param name="regionName">O nome da região para criar o sprite.</param>
    /// <returns>o novo sprite com a textura de região com o nome especificado.</returns>
    public Sprite CreateSprite(string regionName)
    {
        TextureRegion region = GetRegion(regionName);
        return new Sprite(region);
    }

    /// <summary>
    /// Adiciona uma animação para a textura de atlas com um nome especificado.
    /// </summary>
    /// <param name="animationName">O nome da animação para adicionar.</param>
    /// <param name="animation">A animação para adicionar.</param>
    public void AddAnimation(string animationName, Animation animation)
    {
        _animations.Add(animationName, animation);
    }

    /// <summary>
    /// Retorna a animação do atlas de textura com o nome especificado.
    /// </summary>
    /// <param name="animationName">O nome da animação para ser retornado.</param>
    /// <returns>A animação com o nome específico.</returns>
    public Animation GetAnimation(string animationName)
    {
        return _animations[animationName];
    }

    /// <summary>
    /// Remove uma animação com o nome especificado do atlas de textura.
    /// </summary>
    /// <param name="animationName">O nome da animação para ser removido.</param>
    /// <returns>Verdadeiro se for removido com sucesso; do contrário, falso.</returns>
    public bool RemoveAnimation(string animationName)
    {
        return _animations.Remove(animationName);
    }

    /// <summary>
    /// Cria um novo sprite animado usando a animação desse atlas de textura com nome específico.
    /// </summary>
    /// <param name="animationName">O nome da animação a ser utilizado.</param>
    /// <returns>O novo AnimatedSprite utilizado com a animação de nome especificado.</returns>
    public AnimatedSprite CreateAnimatedSprite(string animationName)
    {
        Animation animation = GetAnimation(animationName);
        return new AnimatedSprite(animation);
    }
}