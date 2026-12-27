# App usage

## Image Tool
![Image Text](images/image_tool.png)

This tool lets you create image files that in a format, that is compatible with the trilogy. you can choose to pack the image files into one single IMGB file (useful for XGR/XFV/XWB pack format), or just have them be separate IMGB files. after the conversion, you will get a header block file, which would contain the necessary info of the image data that is packed inside the IMGB file.

Supported DDS pixel formats:
- DXT1 or BC1
- DXT3 or BC2
- DXT5 or BC5
- R8G8B8A8 or Uncompressed DDS
- R8 or Single channel DDS

**Batch Mode** lets you handle multiple image files and you can use a single set of conversion options or define how the tool will handle each image, in a `batch_mode.json` file. the following property values are supported:
<br>
- `blockType`: txb or vtex
  
- `GTEXVersion` : 1, 2 or 3

- `isSingleIMGB` : true or false

- `R8G8B8A8_Type` : Default or Type3

Json schema example:
```json
{
    "imageInfo": [
        {
            "name": "bd03_mk_both_d.dds",
            "convertOptions" : {
                "blockType": "txb",
                "GTEXVersion": 2,
                "isSingleIMGB": true,
                "R8G8B8A8_Type": "Default"
            }
        },
        {
            "name": "cm_sky_color1_volume.dds",
            "convertOptions": {
                "blockType": "txb",
                "GTEXVersion": 3,
                "IsSingleIMGB": true,
                "R8G8B8A8_Type": "Default"
            }
        },
        {
            "name": "DF02_CB_R_cbmap.dds",
            "convertOptions": {
                "blockType": "txb",
                "GTEXVersion": 2,
                "isSingleIMGB": true,
                "R8G8B8A8_Type": "Default"
            }            
        },
        {
            "name": "titlew01.dds",
            "convertOptions": {
                "blockType": "txb",
                "GTEXVersion": 3,
                "IsSingleIMGB": true,
                "R8G8B8A8_Type": "Default"
            }
        },
        {
            "name": "v412ec92409036e_cbmap.dds",
            "convertOptions": {
                "blockType": "vtex",
                "GTEXVersion": 2,
                "isSingleIMGB": true,
                "R8G8B8A8_Type": "Default"
            }
        }
    ]
}
```

## Pack Tool
![Image Text](images/pack_tool.png)

This tool lets you create a WPD type mini archive of files inside a folder. the packing order (or the order by which each file is packed) is sequential by default and if you want a specific order, then you can define how each file is ordered, in a json file. make sure to keep the JSON file outside the folder that you are packing so that the tool does not pick that up as a potential file to pack. 

Json schema example:
```json
{
    "packedFiles":[
        "bd03_mk_both_d.txb",
        "cm_sky_color1.txb",
        "DF02_CB_R.txb",
        "v412ec92409036e.vtex"
    ]
}
```

## Image Viewer
![Image Text](images/image_viewer.png)

This tool lets you view image files, that are stored inside the different WPD type mini archives with a paired IMGB file, from TRB files with its paired IMGB file, from different header block files and IMGB file, and directly load from a IMGB file with user defined image info. the paired IMGB file, must be present next to the WPD or TRB type archive file.

## Pack Viewer
![Image Text](images/pack_viewer.png)

This tool lets you view the WPD type mini archive as well as helps in generating JSON or TXT file containing the order of the pack file.

## Archive Manager
![Image Text](images/archive_manager.png)

This tool lets you unpack or build the 'white' archive files as well as unpack the gamedata out of these archives. 

Do note that for the PS3 versions, you would have to decrypt the `ps3.sdat` white archives present in the sys folders, with the rpcs3 emulator's **Decrypt PS3 Binaries** option. after using this option, you would get a separate decrypted file and you would have to rename that to the correct white archive naming convention expected by this tool. for instance if the sdat filename was `white_scru.ps3.sdat`, then you would have to rename the decrypted file to `white_scru.ps3.bin`.

## Filelist Manager
![Image Text](images/filelist_manager.png)

**Important:** The *Select Game:* options determines how this tool's options functions. make sure to select the right game from this option before using any of the functions.

### Filelist tools
This section contains tools that allows you to modify/view the filelist data.

#### JSON options
- ***Unpack as JSON*** option will unpack the filelist file as a json file. the necessary data to rebuild the data back to the filelist file will all be present in this JSON file.
- The ***Repack JSON*** option will repack the json data, to the trilogy's filelist format.

##### JSON structures
The structure of the unpacked JSON file will differ based on the selected game.

**XIII-1**
```json
{
  "fileCount": 4,
  "chunkCount": 1,
  "data": {
    "Chunk_0": [
      {
        "fileCode": 553656330,
        "fileInfo": "0:100:76:mot/pc/sk_c001_lt/lsdpack.bin"
      },
      {
        "fileCode": 553656897,
        "fileInfo": "1:48100:2e060:mot/pc/sk_c001_lt/s1.white.win32.bin"
      },
      {
        "fileCode": 553665089,
        "fileInfo": "5e:80:e:mot/pc/sk_c002_sn/s1.white.win32.bin"
      },
      {
        "fileCode": 553665121,
        "fileInfo": "5f:1000:3cf:mot/pc/sk_c002_sn/t1.white.win32.bin"
      }
    ]
  }
}
```

**XIII-2** and **XIII-LR**
```json
{
  "encrypted": true,
  "seedA": 14468517168260231925,
  "seedB": 6983995975973249367,
  "encryptionTag(DO_NOT_CHANGE)": 501232760,
  "fileCount": 5,
  "chunkCount": 1,
  "data": {
    "Chunk_0": [
      {
        "fileCode": 16785408,
        "fileTypeID": 16,
        "fileInfo": "0:4e9a68:27052f:chr/pc/c001/bin/c001.win32.imgb"
      },
      {
        "fileCode": 16785664,
        "fileTypeID": 16,
        "fileInfo": "4e1:1524a3:96de8:chr/pc/c001/bin/c001.win32.trb"
      },
      {
        "fileCode": 16786432,
        "fileTypeID": 16,
        "fileInfo": "60f:3d7f5:c0ed:chr/pc/c001/bin/c001_def.win32.mpk"
      },
      {
        "fileCode": 16786433,
        "fileTypeID": 16,
        "fileInfo": "628:3f515:cfc8:chr/pc/c001/bin/c001_rain.win32.mpk"
      },
      {
        "fileCode": 16786434,
        "fileTypeID": 16,
        "fileInfo": "642:3fff5:d3f8:chr/pc/c001/bin/c001_snow.win32.mpk"
      }      
    ]
  }
}
```

#### TXT options
- The ***Unpack as TXTs*** option will unpack the filelist file into multiple text files depending on the number of chunks present in the filelist. an #info.txt file containing core information about the filelist, will be generated next to the Chunk_## text files. all of these files will be unpacked inside a folder next to the filelist file.
- The ***Repack TXTs*** option will repack the files inside the folder, to the trilogy's filelist format.

##### TXT structures
The structure of the data in the Chunk_## text files and the #info.txt file, will differ based on the selected game.

**XIII-1**
- #info.txt
```
fileCount: 4
chunkCount: 1
```

- Chunk_##.txt
```
553656897|0:48100:2e060:mot/pc/sk_c001_lt/s1.white.win32.bin
553665089|5d:80:e:mot/pc/sk_c002_sn/s1.white.win32.bin
553665121|5e:1000:3cf:mot/pc/sk_c002_sn/t1.white.win32.bin
553673281|5f:80:e:mot/pc/sk_c003_sz/s1.white.win32.bin
```

**XIII-2** and **XIII-LR**
- #info.txt
```
encrypted: true
seedA: 14468517168260231925
seedB: 6983995975973249367
encryptionTag(DO_NOT_CHANGE): 501232760
fileCount: 5
chunkCount: 1
```

- Chunk_##.txt
```
16785408|16|0:4e9a68:27052f:chr/pc/c001/bin/c001.win32.imgb
16785664|16|4e1:1524a3:96de8:chr/pc/c001/bin/c001.win32.trb
16786432|16|60f:3d7f5:c0ed:chr/pc/c001/bin/c001_def.win32.mpk
16786433|16|628:3f515:cfc8:chr/pc/c001/bin/c001_rain.win32.mpk
16786434|16|642:3fff5:d3f8:chr/pc/c001/bin/c001_snow.win32.mpk
```

### Path Generator tools
These options help in generating the necessary path data for a supported path type (see [supported paths](src/WhiteFilelistManager/SupportedPaths.md)), in JSON or TXT format. the generated data can then have to be copied inside the unpacked filelist-JSON file or in one the Chunk_## text files, if you had used the ***Unpack as TXTs*** option. 

#### Single Mode
- The ***Generate JSON Output*** will create the necessary path data that can be easily be copied into the JSON file, if you had used the ***Unpack as JSON*** option. 
- The ***Generate TXT Output*** will create the necessary path data that can be easily be copied into the Chunk_## text file, if you had used the ***Unpack as TXTs*** option. 

#### Batch Mode
- The same type of options would also be present in the **Batch Mode** tab and you can use that to generate multiple paths data by providing the folder containing your new files with the correct virtual directory.
- When generating id based paths with the **Batch Mode** tab's options, you have to create a txt file called '#id-based_paths' inside the folder containing your new files and have the id based paths be written there along with the id number. the `|` character should be used to separate the path and your id.

For example, if you are generating new sound file paths, then your #id-based_paths text file should be written like this:
```
sound/pack/2028/snls160foley02.win32.scd|5
sound/pack/2069/snls140foley02.win32.scd|8
sound/pack/2069/snls140add04.win32.scd|26
```

- The ***Generate Filelist*** option allows you to generate a new filelist from scratch by providing the folder containing your new files with the correct virtual directory. using this filelist, you can repack the folder that you provided into a white archive file with the Archive Manager. the same step that is given for generating id based paths with the **Batch Mode** (refer to the previous step), is applicable for this filelist generation option as well.
- The ***Patch to Filelist*** option allows you to patch new paths into an existing filelist. this works similarly to the generate option and you would have to rebuild the respective archive that is paired with the filelist file. you have to first unpack the archive, before patching its paired filelist else you would not be able to unpack it properly. do note that this patching option, would remove duplicate file paths from the filelist file.

#### Tips
- Ensure that you have set the correct game from the **Select Game** section of this tool before generating the path data.

- Before you add in your newly generated path data, decide whether you want to repack the new file into the white archive or if you want to use the layeredFS plugin to sideload the new file at runtime. if you are going with the former option, then make sure to unpack the white_img archive first and copy the new file with the correct virtual directory.

- Its highly recommended to first try and get used to the **Single Mode** tab's options. once you are familiar enough with this process, you can then use the **Batch Mode** tab's options.

- For paths that require an id, you can use a number that is somewhat closer to the max limit specified in the Number Input window, which you will get as soon as you try generating path data for such types of paths.

- For paths that are zone based, if your new path is adding a new zone into the game, then you have to specify your new zone's id in the input window when prompted.

- The path data has to be pasted in the JSON or Chunk_## text file according to the filecode sequence. (this will be the first number after the `|` character, if you had used the ***Generate TXT Output*** option)
<br>For example let's say your generated path data has a filecode value of `152900` and there is a filecode and path data in the JSON or Chunk_## text file, that has a filecode value of `152800`. your newly generated path data would have to be after the `152800` path data.

- If you are repacking the new file back into the white archive and you want your file to be compressed when repacking, then you can set the third `0` from the virtual path data, to `1`.
<br>For example, if your generated path data's virtual path is `0:0:0:mot/pc/sk_c001_lt/s1.white.win32.bin`, then it should be `0:0:1:mot/pc/sk_c001_lt/s1.white.win32.bin`. make sure you do not do this for `.scd` type files as they should always be stored uncompressed inside the white archive.

- After you have added your necessary path data, use the appropriate Repack options from the **Filelist Tools** section, to rebuild the data back to the filelist format.
