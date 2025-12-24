const CopyWebpackPlugin = require('copy-webpack-plugin');

const path = require("path");
const outDirJs = path.resolve(__dirname, "../Pkg/Expertus.Creatio/Files/src/js");
const outDirImg = path.resolve(__dirname, "../Pkg/Expertus.Creatio/Files/src/img");
const outDirLcz = path.resolve(__dirname, "../Pkg/Expertus.Creatio/Files/src/lcz");

module.exports = {
    entry: {
        "expertus": "./@expertus/index.ts"
    },
    mode: "development",
    module: {
        rules: [
            {
                test: /\.tsx?$/,
                loader: "ts-loader",
                options: { allowTsInNodeModules: true }
            }
        ]
    },
    resolve: {
        extensions: [".tsx", ".ts", ".js", ".json", ".svg"]
    },
    output: {
        path: outDirJs,
        filename: "[name].js",
        libraryTarget: "amd"
    },
    devtool: 'source-map',
    plugins: [
        new CopyWebpackPlugin({
            patterns: [
                {
                    from: '**.png',
                    context: '@expertus/img',
                    to: outDirImg,
                    noErrorOnMissing: true
                },
                {
                    from: '**.svg',
                    context: '@expertus/img',
                    to: outDirImg,
                    noErrorOnMissing: true
                },
                {
                    from: '**.json',
                    context: '@expertus/lcz',
                    to: outDirLcz
                }
            ]
        })
    ],
    watchOptions: {
        ignored: /node_modules/
    }
};
