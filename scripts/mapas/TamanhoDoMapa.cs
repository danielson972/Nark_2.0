using Godot;

public partial class TamanhoDoMapa : Node2D
{
	// A camada de chão da Vila ocupa 288 × 185 células de 16 unidades.
	private static readonly Vector2 TamanhoDaVila = new(4608, 2960);

	[Export] public Camera2D CameraDoMapa { get; set; }

	public override void _EnterTree() => IgualarAVila(this, CameraDoMapa);

	public static void IgualarAVila(Node2D mapa, Camera2D camera)
	{
		var inicio = new Vector2(camera.LimitLeft, camera.LimitTop);
		var tamanho = new Vector2(camera.LimitRight, camera.LimitBottom) - inicio;
		var proporcao = TamanhoDaVila / tamanho;
		var personagens = new System.Collections.Generic.List<(Node2D No, Vector2 Escala)>();
		foreach (Node no in mapa.FindChildren("*", "CharacterBody2D", true, false))
		{
			var personagem = (Node2D)no;
			personagens.Add((personagem, personagem.GlobalScale));
		}

		mapa.Scale *= proporcao;
		foreach (var (personagem, escala) in personagens)
			personagem.GlobalScale = escala;

		camera.LimitLeft = Mathf.RoundToInt(inicio.X * proporcao.X);
		camera.LimitTop = Mathf.RoundToInt(inicio.Y * proporcao.Y);
		camera.LimitRight = camera.LimitLeft + (int)TamanhoDaVila.X;
		camera.LimitBottom = camera.LimitTop + (int)TamanhoDaVila.Y;
	}
}
