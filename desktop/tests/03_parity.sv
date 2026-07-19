module dut(input logic [7:0] data, output logic parity);
  assign parity = ^data;
endmodule

module tb;
  logic [7:0] data;
  logic parity;
  integer i;
  dut u(data,parity);
  initial begin
    for(i=0;i<256;i=i+1) begin
      data=i; #1;
      if(parity !== ^data) $fatal(1, "data=%0h failed", data);
    end
    $display("SVSPRINT_PASS parity");
    $finish;
  end
endmodule
