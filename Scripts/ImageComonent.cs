using System.Collections.Generic;
using Godot;

public struct RoomButton
{
    public Vector2 Position;
    public string Text;
    public int RoomTarget;
}

public class RoomTexture
{
    private Texture2D Texture;
    private List<RoomButton> Buttons;
    public readonly Vector2 OriginalSize;

    public RoomTexture(string path)
    {
        Image img = Image.LoadFromFile(path);
        OriginalSize = img.GetSize(); 
        img.Resize((int)MainComponent.WindowSize.X, (int)MainComponent.WindowSize.Y, Image.Interpolation.Lanczos);
        Texture = ImageTexture.CreateFromImage(img);
        Buttons = new List<RoomButton>();
    }

    public Texture2D GetTexture()
    {
        return Texture;
    }

    public void AddButton(RoomButton button)
    {
        Buttons.Add(button);
    }

    public void AddButton(Vector2 position, string text, int roomNumber)
    {
        RoomButton newButton = new RoomButton()
        {
            Position = position, 
            Text = text,
            RoomTarget = roomNumber
        };
        Buttons.Add(newButton);
    }

    public void AddButtons(List<RoomButton> buttons)
    {
        Buttons.AddRange(buttons);
    }

    public int ButtonsCount => Buttons.Count;

    public RoomButton GetButton(int index)
    {
        return Buttons[index];
    }

    public List<RoomButton> GetButtons()
    {
        return Buttons;
    }

    public void Show()
    {
        MainComponent.Container.Texture = Texture;
        MainComponent.Container.Position = -MainComponent.WindowSize * ((MainComponent.Scale - 1.0f) / 2.0f);
        CreateButtons();
    }

    private void CreateButtons()
    {
        MainComponent.ButtonManager.Call("clear");

        foreach(var newButton in Buttons)
        {
            Button button = (Button)MainComponent.ButtonManager.Call("add_anim_button", newButton.Position, newButton.Text);
            button.Pressed += () =>
            {
                MainComponent.RoomTextures[newButton.RoomTarget].Show();
            };
        }
    }
}