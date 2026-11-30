using Godot;

public partial class PortaAco : Node2D
{
	[Export] public float AlcanceInteracao { get; set; } = 112f;

	private Sprite2D _sprite;
	private CollisionShape2D _bloqueio;
	private bool _acionada;

	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
		_bloqueio = GetNode<CollisionShape2D>("Batente/Bloqueio");
	}

	public override void _UnhandledInput(InputEvent evento)
	{
		if (_acionada || evento.IsEcho() || !evento.IsActionPressed("interagir"))
			return;

		foreach (Node no in GetTree().GetNodesInGroup("herois"))
		{
			if (no is not MovimentoHeroi heroi || heroi.Vida <= 0 || heroi.EmDialogo
				|| heroi.EmInventario || heroi.Coletando
				|| heroi.GlobalPosition.DistanceTo(_bloqueio.GlobalPosition) > AlcanceInteracao)
				continue;

			_acionada = true;
			GetViewport().SetInputAsHandled();
			int ultimoQuadro = _sprite.Hframes * _sprite.Vframes - 1;
			var abertura = CreateTween();
			abertura.TweenMethod(Callable.From<float>(quadro => _sprite.Frame = Mathf.FloorToInt(quadro)),
				0f, ultimoQuadro, 0.7);
			abertura.TweenCallback(Callable.From(() => _bloqueio.SetDeferred(CollisionShape2D.PropertyName.Disabled, true)));
			return;
		}
	}
}
