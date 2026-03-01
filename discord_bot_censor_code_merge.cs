{{/* 
This script will listen for blocked words, and if a blocked word is detected:
direct message the offender, delete the message, and send a warning message in the channel.
*/}}

{{/* require blocked text to either have a space before or be the first word */}}
{{ $PREFIX := "(?:^|[^a-zA-Z0-9])+" }}
{{/* require blocked text to either be the last word or have a space after it */}}
{{ $SUFIX := "(?:$|[^a-zA-Z0-9])+" }}

{{/* allow any number of non-letter characters between each letter */}}
{{ $SPLITTER := "[^a-zA-Z0-9]*" }}

{{ $a := "[аАaA@ä]" }}
{{ $e := "[eE3é]" }}
{{ $f := "[fF]" }}
{{ $g := "[gG]" }}
{{ $i := "[1li|LI!]" }}
{{ $n := "[nN]" }}
{{ $o := "[oO0]" }}
{{ $r := "[rR]" }}
{{ $s := "[sSzZ$5]" }}
{{ $t := "[tT]" }}
{{ $d := "[dD]" }}

{{/* SLUR REGEX ONLY */}}
{{ $exactWordRegex := (joinStr "|"

"^\b$  nword"
(joinStr "" $PREFIX 
    (joinStr $SPLITTER 
        $n 
        (joinStr "" "(" $i "|" $o "|8)") 
        $g 
        (joinStr "" "(" (joinStr "" $g $a) "|" (joinStr "" $g $e $r) ")?") 
        (joinStr "" "(" $s ")?")
    ) 
$SUFIX)

"^\b$  fslur"
(joinStr "" $PREFIX 
    (joinStr $SPLITTER 
        $f $a $g 
        (joinStr "" "(" (joinStr "" $g $o $t) "|" (joinStr "" $g $i $t) ")?")
    ) 
$SUFIX)

"^\b$  rslur"
(joinStr "" $PREFIX 
    (joinStr $SPLITTER 
        $r $e $t $a $r $d 
        (joinStr "" "(" $e $d ")?")
    ) 
$SUFIX)

)}}

{{ $regex := $exactWordRegex }}

{{ $blockedMessageResponse := "Be respectful. Slurs are not allowed on this server.\n\nYou have been kicked for violating chat rules." }}
{{ $tempMessageDisplayTimeInSeconds := 25 }}

{{/* find all regex matches */}}
{{$regexMatches := reFindAll $regex .Message.Content}}

{{if ne (len $regexMatches) 0 }}

	{{$messageUnderlined := ""}}
	{{- range $regexMatchCount, $subString := (reSplit $regex .Message.Content)}}
		{{$messageUnderlined = (joinStr "" $messageUnderlined $subString)}}
		{{if (gt (len $regexMatches) $regexMatchCount)}}
			{{$messageUnderlined = (joinStr ""  $messageUnderlined "__" (index $regexMatches $regexMatchCount) "__")}}
		{{end}}
	{{- end}}

	{{$embed := cembed 
		"title" "Message Deleted" 
		"description" $blockedMessageResponse
		"color" 15158332 
		"fields" (cslice 
			(sdict "name" "Your Message" "value" $messageUnderlined "inline" false)
			(sdict "name" "Blocked Word(s)" "value" (joinStr ", " (reFindAll $regex .Message.Content)) "inline" false)
		)
	}}
	{{ sendDM $embed }}

	{{ deleteMessage nil .Message.ID 0 }}

	{{$embed := cembed 
		"description" (joinStr " " .User.Mention " was kicked for using a slur.")
		"color" 15158332 
	}}
	{{ $tempMessageId := sendMessageRetID nil $embed }}
	{{ deleteMessage nil $tempMessageId $tempMessageDisplayTimeInSeconds }}

	{{$embed := cembed 
		"title" "Deleted Message" 
		"description" $messageUnderlined
		"color" 15158332 
		"fields" (cslice 
			(sdict "name" "Blocked Word(s)" "value" (joinStr ", " (reFindAll $regex .Message.Content)) "inline" false)
			(sdict "name" "User" "value" (.User.Mention) "inline" true) 
			(sdict "name" "Channel" "value" (.Channel.Mention) "inline" true) 
		)
		"timestamp" .Message.Timestamp
	}}
	{{ sendMessage "bot-log" $embed }}

{{ end }}
