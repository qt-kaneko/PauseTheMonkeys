A mod for [Do Not Feed the Monkeys](https://store.steampowered.com/app/658850) that pauses time while you are not:
- Watching cameras
- Sleeping
- Working
- Shopping
- Playing the "Steamity Game"

![Preview](assets/preview.webp)

## How to install

1. Download [PauseTheMonkeys.zip](../../releases/latest/download/PauseTheMonkeys.zip)
2. Extract the archive contents into your game folder
3. Enjoy the game!

## How to build (for developers)

1. Clone the repo
   ```shell
   git clone https://github.com/qt-kaneko/PauseTheMonkeys.git
   ```

2. Copy [Directory.Build.props.user.example](Directory.Build.props.user.example) to `Directory.Build.props.user` and set GameDir to your game directory
   ```shell
   sed 's|<GameDir></GameDir>|<GameDir>YOUR_PATH_HERE</GameDir>|g' Directory.Build.props.user.example > Directory.Build.props.user
   ```

3. Build the project
   ```shell
   dotnet publish
   ```