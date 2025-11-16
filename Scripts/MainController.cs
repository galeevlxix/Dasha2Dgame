using System.Collections.Generic;
using Godot;

public partial class MainController : Node2D
{
	public override void _Ready()
	{
		MainComponent.WindowSize = GetWindow().Size;
		MainComponent.MousePosition = MainComponent.WindowSize / 2.0f;

		MainComponent.RoomTextures = new List<RoomTexture>()
        {
            new RoomTexture(MainComponent.ContentDir + "img1.jpg"),
			new RoomTexture(MainComponent.ContentDir + "img2.jpg"),
			new RoomTexture(MainComponent.ContentDir + "img3.jpg"),
			new RoomTexture(MainComponent.ContentDir + "img4.jpg"),
			new RoomTexture(MainComponent.ContentDir + "img5.jpg"),
        };	

		MainComponent.RoomTextures[0].AddButton(MainComponent.WindowSize / 4.0f * 1, "go to img2", 1);
		MainComponent.RoomTextures[0].AddButton(MainComponent.WindowSize / 4.0f * 2, "go to img3", 2);
		MainComponent.RoomTextures[0].AddButton(MainComponent.WindowSize / 4.0f * 3, "go to img4", 3);
		MainComponent.RoomTextures[0].AddButton(MainComponent.WindowSize / 4.0f * 4, "go to img5", 4);

		MainComponent.RoomTextures[1].AddButton(MainComponent.WindowSize / 4.0f * 1, "go to img1", 0);
		MainComponent.RoomTextures[1].AddButton(MainComponent.WindowSize / 4.0f * 2, "go to img3", 2);
		MainComponent.RoomTextures[1].AddButton(MainComponent.WindowSize / 4.0f * 3, "go to img4", 3);
		MainComponent.RoomTextures[1].AddButton(MainComponent.WindowSize / 4.0f * 4, "go to img5", 4);

		MainComponent.RoomTextures[2].AddButton(MainComponent.WindowSize / 4.0f * 1, "go to img1", 0);
		MainComponent.RoomTextures[2].AddButton(MainComponent.WindowSize / 4.0f * 2, "go to img2", 1);
		MainComponent.RoomTextures[2].AddButton(MainComponent.WindowSize / 4.0f * 3, "go to img4", 3);
		MainComponent.RoomTextures[2].AddButton(MainComponent.WindowSize / 4.0f * 4, "go to img5", 4);

		MainComponent.RoomTextures[3].AddButton(MainComponent.WindowSize / 4.0f * 1, "go to img1", 0);
		MainComponent.RoomTextures[3].AddButton(MainComponent.WindowSize / 4.0f * 2, "go to img2", 1);
		MainComponent.RoomTextures[3].AddButton(MainComponent.WindowSize / 4.0f * 3, "go to img3", 2);
		MainComponent.RoomTextures[3].AddButton(MainComponent.WindowSize / 4.0f * 4, "go to img5", 4);

		MainComponent.RoomTextures[4].AddButton(MainComponent.WindowSize / 4.0f * 1, "go to img1", 0);
		MainComponent.RoomTextures[4].AddButton(MainComponent.WindowSize / 4.0f * 2, "go to img2", 1);
		MainComponent.RoomTextures[4].AddButton(MainComponent.WindowSize / 4.0f * 3, "go to img3", 2);
		MainComponent.RoomTextures[4].AddButton(MainComponent.WindowSize / 4.0f * 4, "go to img4", 3);

		MainComponent.Container = GetNode<TextureRect>("TextureContainer");
		MainComponent.ButtonManager = GetNode<Node2D>("ButtonManager");

		MainComponent.Container.Size = MainComponent.WindowSize * MainComponent.Scale;

		MainComponent.RoomTextures[0].Show();
	}

	public override void _Process(double delta)
	{
		Vector2 moveVector = GetMoveVector();
		MoveTextureContainer(moveVector, (float)delta);

		GD.Print(moveVector);
	}

    public override void _Input(InputEvent @event)
    {
        base._Input(@event);

		if(@event is InputEventKey && (@event as InputEventKey).IsReleased())
        {
			switch((@event as InputEventKey).Keycode)
            {
                case Key.Escape:
					GetTree().Quit();					
				break;
            }
        }

		if(@event is InputEventMouseMotion)
        {
			MainComponent.MousePosition = (@event as InputEventMouseMotion).Position;
		}
    }

	public Vector2 GetMoveVector()
    {
        Vector2 triggerZone = MainComponent.WindowSize * MainComponent.ZoneRatio;
		
		if (MainComponent.MousePosition.X > triggerZone.X &
			MainComponent.MousePosition.Y > triggerZone.Y &
			MainComponent.MousePosition.X < MainComponent.WindowSize.X - triggerZone.X &
			MainComponent.MousePosition.Y < MainComponent.WindowSize.Y - triggerZone.Y)
        {
            return new Vector2(0.0f, 0.0f);
        }

		Vector2 center = MainComponent.WindowSize / 2.0f;
		return (center - MainComponent.MousePosition).Normalized();
    }

	public void MoveTextureContainer(Vector2 moveVector, float delta)
    {
		Vector2 newPosition = MainComponent.Container.Position + moveVector * MainComponent.Speed * delta;

		if (newPosition.Y <= 0 && newPosition.Y + MainComponent.Container.Size.Y >= MainComponent.WindowSize.Y + 1.0f )
        {
            Vector2 pos = MainComponent.Container.Position;
			pos.Y = newPosition.Y;
            MainComponent.Container.Position = pos;
        }

		if (newPosition.X <= 0 && newPosition.X + MainComponent.Container.Size.X >= MainComponent.WindowSize.X + 1.0f)
        {
			Vector2 pos = MainComponent.Container.Position;
			pos.X = newPosition.X;
            MainComponent.Container.Position = pos;
        }
    }
}
